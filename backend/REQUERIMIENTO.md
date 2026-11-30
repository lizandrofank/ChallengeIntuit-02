# Documentación del requerimiento: control de consultas de nutrición

## Objetivo

Aplicar las reglas de cupo para consultas de nutrición y evitar que un afiliado tenga más de una consulta atendida dentro del mismo mes.

La configuración actual se encuentra en `appsettings.json`:

```json
{
  "PoliticaCupo": {
	"Especialidad": "Nutrición",
	"MaximoAnual": 6,
	"MaximoMensual": 1,
	"Modalidad": "Presencial"
  }
}
```

Los valores se registran mediante `IOptions<PoliticaCupoOptions>` en `Program.cs`.

## Reglas implementadas

### 1. Límite anual

Al crear una consulta, el sistema cuenta las consultas con estado `Atendido` del afiliado durante el año correspondiente. Cuando alcanza el máximo configurado, actualmente 6 consultas, el afiliado queda bloqueado para nuevas consultas aplicables.

El mensaje devuelto es:

```text
El afiliado alcanzó el cupo máximo de 6 consultas de Nutrición por año.
```

El número y la especialidad se obtienen de la configuración, por lo que el mensaje se adapta si cambian `MaximoAnual` o `Especialidad`.

### 2. Límite mensual

Al crear una consulta, `PoliticaCupoService.ValidarAsync` verifica las consultas `Atendido` del mismo afiliado dentro del mes de la fecha solicitada.

Si se alcanza `MaximoMensual`, la operación se rechaza con el mensaje configurado para el límite mensual.

### 3. Una consulta atendida por mes

Antes de cambiar una consulta a `Atendido`, `ValidarAtencionAsync` verifica que no exista otra consulta que cumpla todas estas condiciones:

- Pertenece al mismo afiliado.
- Está dentro del mismo mes y año.
- Tiene estado `Atendido`.
- Corresponde a la modalidad configurada.
- Corresponde a la especialidad configurada.
- Tiene un identificador diferente de la consulta que se está actualizando.

Si ya existe otra consulta atendida, la operación se rechaza con:

```text
El afiliado ya tiene una consulta atendida dentro del mes para la especialidad nutrición.
```

La consulta actual se excluye mediante `c.Id != consulta.Id`, lo que permite actualizar una consulta que ya está atendida sin considerarla como una segunda consulta.

### 4. Cancelación de las demás consultas del mes

Cuando una consulta se marca como `Atendido`, `CancelarOtrasConsultasDelMesAsync` busca las demás consultas aplicables del mismo afiliado dentro del mes.

Las consultas en estado `Pendiente` o `Confirmado` se cambian automáticamente a `Cancelado`. La consulta atendida no se modifica.

### 5. Actualización del estado

`ConsultasService.UpdateStateAsync` dirige los cambios a `Atendido` mediante `MarkAsAttendedAsync`. Esto garantiza que la validación mensual se ejecute tanto cuando se registra la atención desde el endpoint específico como cuando se modifica el estado mediante el endpoint general.

El flujo es:

1. Buscar la consulta.
2. Validar que no exista otra consulta atendida en el mismo mes.
3. Cambiar el estado a `Atendido`.
4. Cancelar las consultas pendientes o confirmadas restantes del mes.
5. Guardar los cambios.
6. Sincronizar el estado y el contador anual del afiliado.

## Validación de fechas al crear consultas

Las fechas se convierten a UTC mediante `ToUtc()`.

La comparación se realiza con precisión de minuto. El minuto actual del sistema se considera válido; solo se rechazan minutos anteriores.

Por ejemplo, si el sistema está en `10:30:45`, una consulta para `10:30:00` no se rechaza por los segundos. Una consulta para `10:29` sí se rechaza.

El mensaje para una fecha anterior es:

```text
No se puede agendar una consulta en una fecha pasada.
```

## Alta y actualización de afiliados

### Alta

El endpoint `POST /Afiliados` valida que `NombreCompleto` y `DNI` estén informados. El backend asigna automáticamente:

- `Id`.
- `createdAt` en UTC.
- `isActive = true`.

### Actualización

El endpoint `PUT /Afiliados/{id}` actualiza los siguientes campos:

- `NombreCompleto`.
- `DNI`.
- `Email`.
- `Telefono`.
- `Plan`.

Los campos de control (`ConsultasUsadas`, `Bloqueado`, `FechaBloqueo`, `createdAt` e `isActive`) no se modifican desde este endpoint.

## Endpoints relevantes

| Método | Endpoint | Descripción |
|---|---|---|
| `POST` | `/Afiliados` | Crear un afiliado |
| `PUT` | `/Afiliados/{id}` | Actualizar un afiliado |
| `POST` | `/Consultas` | Crear una consulta |
| `POST` | `/Consultas/{id}/atencion` | Registrar una consulta como atendida |
| `PUT` | `/Consultas/{id}/estado` | Actualizar el estado de una consulta |
| `POST` | `/Consultas/cancelar/{id}` | Cancelar una consulta |
| `POST` | `/Consultas/{id}/inasistencia` | Registrar una inasistencia |

## Ejemplo de actualización de estado

```http
PUT /Consultas/15/estado
Content-Type: application/json
```

```json
{
  "estado": "Atendido"
}
```

Si el afiliado ya tiene otra consulta atendida dentro del mismo mes, la API responde `400 Bad Request` con el mensaje correspondiente.

## Archivos involucrados

- `backend/Models/PoliticaCupoOptions.cs`: define los límites y la modalidad aplicable.
- `backend/appsettings.json`: contiene la configuración actual del cupo.
- `backend/Services/PoliticaCupoService.cs`: contiene las validaciones de cupo, la validación mensual y la cancelación de consultas restantes.
- `backend/Services/ConsultasService.cs`: coordina el alta, la actualización de estados y la aplicación de las reglas antes de guardar.
- `backend/Services/AfiliadosService.cs`: contiene el alta y actualización de afiliados, incluido `Plan`.
- `backend/Controllers/ConsultasController.cs`: expone los endpoints de atención y actualización de estado.
- `backend/Controllers/AfiliadosController.cs`: expone los endpoints de alta y actualización de afiliados.
- `backend/Helpers/DateTimeExtensions.cs`: normaliza las fechas a UTC.

## Consideraciones para el frontend

- Enviar las fechas de consulta en un formato ISO 8601, preferiblemente con zona horaria o en UTC.
- Mostrar el mensaje recibido en la propiedad `mensaje` cuando la API responda `400 Bad Request`.
- No permitir que el usuario intente marcar como atendida una segunda consulta del mismo afiliado dentro del mes, aunque la validación definitiva debe permanecer en el backend.
- En el `PUT /Afiliados/{id}`, enviar el campo `plan` si se desea modificarlo.
- Después de modificar interfaces o servicios durante una sesión de depuración, detener y reiniciar la aplicación, ya que Hot Reload no puede aplicar algunos cambios estructurales.
