using ConsultasPlan.Data;
using ConsultasPlan.Helpers;
using ConsultasPlan.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ConsultasPlan.Services;

public interface IPoliticaCupoService
{
    Task<ResultadoPoliticaCupo> ValidarAsync(
        int afiliadoId,
        int profesionalId,
        DateTime fechaHora,
        ModalidadConsulta modalidad,
        CancellationToken cancellationToken = default);

    Task<ResultadoPoliticaCupo> ValidarAtencionAsync(
        Consulta consulta,
        CancellationToken cancellationToken = default);

    Task CancelarOtrasConsultasDelMesAsync(
        Consulta consultaAtendida,
        CancellationToken cancellationToken = default);

    Task<bool> EsConsultaAplicableAsync(
        Consulta consulta,
        CancellationToken cancellationToken = default);

    Task SincronizarEstadoAfiliadoAsync(
        Afiliado afiliado,
        DateTime fechaReferencia,
        CancellationToken cancellationToken = default);
}

public sealed record ResultadoPoliticaCupo(bool Permitida, string? Mensaje = null);

public class PoliticaCupoService : IPoliticaCupoService
{
    private readonly AppDbContext _context;
    private readonly PoliticaCupoOptions _options;

    public PoliticaCupoService(
        AppDbContext context,
        IOptions<PoliticaCupoOptions> options)
    {
        _context = context;
        _options = options.Value;
    }

    public async Task<ResultadoPoliticaCupo> ValidarAsync(
        int afiliadoId,
        int profesionalId,
        DateTime fechaHora,
        ModalidadConsulta modalidad,
        CancellationToken cancellationToken = default)
    {
        if (modalidad != _options.Modalidad)
            return new ResultadoPoliticaCupo(true);

        var esEspecialidadAplicable = await _context.Profesionales
            .AsNoTracking()
            .AnyAsync(
                p => p.Id == profesionalId && p.Especialidad == _options.Especialidad,
                cancellationToken);

        if (!esEspecialidadAplicable)
            return new ResultadoPoliticaCupo(true);

        fechaHora = fechaHora.ToUtc();
        var inicioAnio = new DateTime(fechaHora.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var finAnio = inicioAnio.AddYears(1);
        var inicioMes = new DateTime(fechaHora.Year, fechaHora.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var finMes = inicioMes.AddMonths(1);

        var consultasAplicables = _context.Consultas
            .AsNoTracking()
            .Where(c =>
                c.AfiliadoId == afiliadoId &&
                c.Profesional != null &&
                c.Profesional.Especialidad == _options.Especialidad &&
                c.Modalidad == _options.Modalidad &&
                c.Estado == EstadoConsulta.Atendido);

        var consultasAnuales = await consultasAplicables
            .CountAsync(c => c.FechaHora >= inicioAnio && c.FechaHora < finAnio, cancellationToken);

        if (consultasAnuales >= _options.MaximoAnual)
        {
            return new ResultadoPoliticaCupo(
                false,
                $"El afiliado alcanzó el límite de {_options.MaximoAnual} consultas de {_options.Especialidad} para el año indicado.");
        }

        var consultasMensuales = await consultasAplicables
            .CountAsync(c => c.FechaHora >= inicioMes && c.FechaHora < finMes, cancellationToken);

        if (consultasMensuales >= _options.MaximoMensual)
        {
            return new ResultadoPoliticaCupo(
                false,
                $"El afiliado ya alcanzó el límite de {_options.MaximoMensual} consulta de {_options.Especialidad} para el mes indicado.");
        }

        return new ResultadoPoliticaCupo(true);
    }

    public async Task<ResultadoPoliticaCupo> ValidarAtencionAsync(
        Consulta consulta,
        CancellationToken cancellationToken = default)
    {
        if (!consulta.AfiliadoId.HasValue ||
            !await EsConsultaAplicableAsync(consulta, cancellationToken))
        {
            return new ResultadoPoliticaCupo(true);
        }

        var fechaHoraUtc = consulta.FechaHora.ToUtc();

        var inicioMes = new DateTime(
            fechaHoraUtc.Year,
            fechaHoraUtc.Month,
            1,
            0,
            0,
            0,
            DateTimeKind.Utc);

        var finMes = inicioMes.AddMonths(1);

        var yaExisteAtendida = await _context.Consultas.AnyAsync(
            c =>
                c.Id != consulta.Id &&
                c.AfiliadoId == consulta.AfiliadoId &&
                c.FechaHora >= inicioMes &&
                c.FechaHora < finMes &&
                c.Estado == EstadoConsulta.Atendido &&
                c.Modalidad == _options.Modalidad &&
                c.Profesional != null &&
                c.Profesional.Especialidad == _options.Especialidad,
            cancellationToken);

        if (yaExisteAtendida)
        {
            return new ResultadoPoliticaCupo(
                false,
                "El afiliado ya tiene una consulta atendida dentro del mes para la especialidad nutrición.");
        }

        return new ResultadoPoliticaCupo(true);
    }

    public async Task CancelarOtrasConsultasDelMesAsync(
        Consulta consultaAtendida,
        CancellationToken cancellationToken = default)
    {
        if (!consultaAtendida.AfiliadoId.HasValue ||
            !await EsConsultaAplicableAsync(consultaAtendida, cancellationToken))
            return;

        var fechaHoraUtc = consultaAtendida.FechaHora.ToUtc();
        var inicioMes = new DateTime(
            fechaHoraUtc.Year,
            fechaHoraUtc.Month,
            1,
            0,
            0,
            0,
            DateTimeKind.Utc);
        var finMes = inicioMes.AddMonths(1);

        var otrasConsultas = await _context.Consultas
            .Where(c =>
                c.Id != consultaAtendida.Id &&
                c.AfiliadoId == consultaAtendida.AfiliadoId &&
                c.FechaHora >= inicioMes &&
                c.FechaHora < finMes &&
                c.Modalidad == _options.Modalidad &&
                c.Profesional != null &&
                c.Profesional.Especialidad == _options.Especialidad &&
                (c.Estado == EstadoConsulta.Pendiente ||
                 c.Estado == EstadoConsulta.Confirmado))
            .ToListAsync(cancellationToken);

        foreach (var consulta in otrasConsultas)
            consulta.Estado = EstadoConsulta.Cancelado;
    }

    public async Task<bool> EsConsultaAplicableAsync(
        Consulta consulta,
        CancellationToken cancellationToken = default)
    {
        if (consulta.Modalidad != _options.Modalidad)
            return false;

        return await _context.Profesionales
            .AsNoTracking()
            .AnyAsync(
                p => p.Id == consulta.ProfesionalId &&
                     p.Especialidad == _options.Especialidad,
                cancellationToken);
    }

    public async Task SincronizarEstadoAfiliadoAsync(
        Afiliado afiliado,
        DateTime fechaReferencia,
        CancellationToken cancellationToken = default)
    {
        var fechaReferenciaUtc = fechaReferencia.ToUtc();
        var inicioAnio = new DateTime(
            fechaReferenciaUtc.Year,
            1,
            1,
            0,
            0,
            0,
            DateTimeKind.Utc);
        var finAnio = inicioAnio.AddYears(1);

        var consultasUsadas = await _context.Consultas
            .CountAsync(c =>
                c.AfiliadoId == afiliado.Id &&
                c.Estado == EstadoConsulta.Atendido &&
                c.Modalidad == _options.Modalidad &&
                c.Profesional != null &&
                c.Profesional.Especialidad == _options.Especialidad &&
                c.FechaHora >= inicioAnio &&
                c.FechaHora < finAnio,
                cancellationToken);

        afiliado.ConsultasUsadas = consultasUsadas;

        var bloqueoDelAnio = afiliado.FechaBloqueo?.Year == fechaReferenciaUtc.Year;
        if (consultasUsadas >= _options.MaximoAnual)
        {
            if (!bloqueoDelAnio)
            {
                afiliado.Bloqueado = true;
                afiliado.FechaBloqueo = fechaReferenciaUtc;
            }
        }
        else if (afiliado.Bloqueado && afiliado.FechaBloqueo.HasValue &&
                 afiliado.FechaBloqueo.Value.Year < fechaReferenciaUtc.Year)
        {
            afiliado.Bloqueado = false;
            afiliado.FechaBloqueo = null;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
