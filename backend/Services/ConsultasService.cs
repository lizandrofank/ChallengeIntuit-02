using ConsultasPlan.Data;
using ConsultasPlan.Helpers;
using ConsultasPlan.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ConsultasPlan.Services;

public interface IConsultasService
{
    Task<List<Consulta>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Consulta?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Consulta>> CreateAsync(CrearConsultaRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<Consulta>> CancelAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Consulta>> MarkAbsenceAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Consulta>> RegisterAttendanceAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Consulta>> UpdateStateAsync(int id, EstadoConsulta estado, CancellationToken cancellationToken = default);
}

public class ConsultasService : IConsultasService
{
    private readonly AppDbContext _context;
    private readonly IPoliticaCupoService _politicaCupoService;
    private readonly PoliticaCupoOptions _politicaCupoOptions;

    public ConsultasService(
        AppDbContext context,
        IPoliticaCupoService politicaCupoService,
        IOptions<PoliticaCupoOptions> politicaCupoOptions)
    {
        _context = context;
        _politicaCupoService = politicaCupoService;
        _politicaCupoOptions = politicaCupoOptions.Value;
    }

    public Task<List<Consulta>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Consultas.Include(c => c.Afiliado).Include(c => c.Profesional).AsNoTracking().ToListAsync(cancellationToken);

    public Task<Consulta?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Consultas.Include(c => c.Afiliado).Include(c => c.Profesional).AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<ServiceResult<Consulta>> CreateAsync(CrearConsultaRequest request, CancellationToken cancellationToken = default)
    {
        var fechaHoraUtc = request.FechaHora.ToUtc();
        var ahoraUtc = DateTime.UtcNow;
        var inicioMinutoActual = new DateTime(
            ahoraUtc.Year,
            ahoraUtc.Month,
            ahoraUtc.Day,
            ahoraUtc.Hour,
            ahoraUtc.Minute,
            0,
            DateTimeKind.Utc);

        if (fechaHoraUtc < inicioMinutoActual)
            return ServiceResult<Consulta>.Invalid("No se puede agendar una consulta en una fecha pasada.");
        if (!request.AfiliadoId.HasValue)
            return ServiceResult<Consulta>.Invalid("El afiliado es obligatorio.");

        var afiliado = await _context.Afiliados.FindAsync(new object[] { request.AfiliadoId.Value }, cancellationToken);
        if (afiliado == null) return ServiceResult<Consulta>.NotFound("Afiliado no encontrado.");
        await _politicaCupoService.SincronizarEstadoAfiliadoAsync(
            afiliado,
            DateTime.UtcNow,
            cancellationToken);
        if (!await _context.Profesionales.AnyAsync(p => p.Id == request.ProfesionalId, cancellationToken))
            return ServiceResult<Consulta>.NotFound("Profesional no encontrado.");

        var esConsultaAplicable = await _politicaCupoService.EsConsultaAplicableAsync(
            new Consulta
            {
                ProfesionalId = request.ProfesionalId,
                Modalidad = request.Modalidad
            },
            cancellationToken);
        if (afiliado.Bloqueado && esConsultaAplicable)
            return ServiceResult<Consulta>.Invalid(
                $"El afiliado alcanzó el cupo máximo de {_politicaCupoOptions.MaximoAnual} consultas de {_politicaCupoOptions.Especialidad} por año.");

        var cupo = await _politicaCupoService.ValidarAsync(request.AfiliadoId.Value, request.ProfesionalId, fechaHoraUtc, request.Modalidad, cancellationToken);
        if (!cupo.Permitida) return ServiceResult<Consulta>.Invalid(cupo.Mensaje!);

        if (await _context.Consultas.AnyAsync(c => c.ProfesionalId == request.ProfesionalId && c.FechaHora == fechaHoraUtc && c.Estado != EstadoConsulta.Cancelado, cancellationToken))
            return ServiceResult<Consulta>.Conflict("El profesional ya tiene una consulta en ese horario.");

        var consulta = new Consulta
        {
            AfiliadoId = request.AfiliadoId,
            ProfesionalId = request.ProfesionalId,
            FechaHora = fechaHoraUtc,
            Modalidad = request.Modalidad,
            Motivo = request.Motivo,
            FechaCreacion = DateTime.UtcNow,
            Estado = EstadoConsulta.Pendiente
        };
        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<Consulta>.Ok(
            await GetByIdAsync(consulta.Id, cancellationToken) ?? consulta);
    }

    public async Task<ServiceResult<Consulta>> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        var consulta = await _context.Consultas.FindAsync(new object[] { id }, cancellationToken);
        if (consulta == null) return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");
        if (consulta.Estado == EstadoConsulta.Atendido)
            return ServiceResult<Consulta>.Invalid("No se puede cancelar una consulta que ya fue atendida.");
        if (consulta.FechaHora.ToUtc() - DateTime.UtcNow < TimeSpan.FromHours(24))
            return ServiceResult<Consulta>.Invalid("No se puede cancelar con menos de 24 horas de anticipación.");
        consulta.Estado = EstadoConsulta.Cancelado;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<Consulta>.Ok(
            await GetByIdAsync(consulta.Id, cancellationToken) ?? consulta);
    }

    public async Task<ServiceResult<Consulta>> MarkAbsenceAsync(int id, CancellationToken cancellationToken = default)
    {
        var consulta = await _context.Consultas.FindAsync(new object[] { id }, cancellationToken);
        if (consulta == null) return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");
        if (consulta.Estado == EstadoConsulta.Atendido)
            return ServiceResult<Consulta>.Invalid("No se puede cambiar el estado de una consulta que ya fue atendida.");
        if (consulta.FechaHora.ToUtc() > DateTime.UtcNow)
            return ServiceResult<Consulta>.Invalid("No se puede registrar una inasistencia sobre una consulta futura.");
        consulta.Estado = EstadoConsulta.Inasistencia;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<Consulta>.Ok(
            await GetByIdAsync(consulta.Id, cancellationToken) ?? consulta);
    }

    public async Task<ServiceResult<Consulta>> RegisterAttendanceAsync(int id, CancellationToken cancellationToken = default)
    {
        var consulta = await _context.Consultas.FindAsync(new object[] { id }, cancellationToken);
        if (consulta == null) return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");
        if (!consulta.FechaHora.IsInCurrentYear())
            return ServiceResult<Consulta>.Invalid("Solo se pueden registrar atenciones de consultas del año en curso.");
        return await MarkAsAttendedAsync(consulta, cancellationToken);
    }

    public async Task<ServiceResult<Consulta>> UpdateStateAsync(int id, EstadoConsulta estado, CancellationToken cancellationToken = default)
    {
        var consulta = await _context.Consultas.FindAsync(new object[] { id }, cancellationToken);
        if (consulta == null) return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");
        if (consulta.Estado == EstadoConsulta.Atendido)
            return ServiceResult<Consulta>.Invalid("No se puede cambiar el estado de una consulta que ya fue atendida.");
        if (estado == EstadoConsulta.Atendido)
            return await MarkAsAttendedAsync(consulta, cancellationToken);

        consulta.Estado = estado;
        await _context.SaveChangesAsync(cancellationToken);
        return ServiceResult<Consulta>.Ok(
            await GetByIdAsync(consulta.Id, cancellationToken) ?? consulta);
    }

    private async Task<ServiceResult<Consulta>> MarkAsAttendedAsync(
        Consulta consulta,
        CancellationToken cancellationToken)
    {
        if (consulta.Estado == EstadoConsulta.Atendido)
            return ServiceResult<Consulta>.Invalid("La consulta ya fue atendida y no se puede volver a modificar.");

        var validacion = await _politicaCupoService.ValidarAtencionAsync(
            consulta,
            cancellationToken);

        if (!validacion.Permitida)
            return ServiceResult<Consulta>.Invalid(validacion.Mensaje!);

        consulta.Estado = EstadoConsulta.Atendido;

        await _politicaCupoService.CancelarOtrasConsultasDelMesAsync(
            consulta,
            cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        if (consulta.AfiliadoId.HasValue)
        {
            var afiliado = await _context.Afiliados.FindAsync(
                new object[] { consulta.AfiliadoId.Value },
                cancellationToken);
            if (afiliado != null)
                await _politicaCupoService.SincronizarEstadoAfiliadoAsync(
                    afiliado,
                    DateTime.UtcNow,
                    cancellationToken);
        }

        return ServiceResult<Consulta>.Ok(
            await GetByIdAsync(consulta.Id, cancellationToken) ?? consulta);
    }
}
