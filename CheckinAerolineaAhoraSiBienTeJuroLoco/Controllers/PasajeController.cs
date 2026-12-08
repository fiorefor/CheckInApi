using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PasajeController : ControllerBase
{
    private readonly CheckInService servicio;

    public PasajeController(CheckInService servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet("{idPasajero:int}")]
    public ActionResult<Pasaje> ObtenerPasaje(int idPasajero)
    {
        // Busca el pasaje asociado al pasajero.
        var pasaje = servicio.ObtenerPasaje(idPasajero);
        if (pasaje == null)
        {
            return NotFound($"No se encontró un pasaje para el pasajero con ID: {idPasajero}");
        }
        return Ok(pasaje);
    }

    // agrega un nuevo pasaje a un pasajero existente
    [HttpPost("{idPasajero:int}")]
    public ActionResult AgregarPasaje(int idPasajero, [FromBody] PasajeRequest datos)
    {
        var (exito, mensaje) = servicio.AgregarPasaje(idPasajero, datos);
        if (!exito)
        {
            if (mensaje.Contains("inexistente") || mensaje.Contains("No existe"))
            {
                return NotFound(mensaje);
            }
            return BadRequest(mensaje);
        }
        return StatusCode(201, mensaje);
    }

    // elimina el pasaje de un pasajero existente
    [HttpDelete("{idPasajero:int}")]
    public ActionResult EliminarPasaje(int idPasajero)
    {
        var (exito, mensaje) = servicio.EliminarPasaje(idPasajero);
        if (!exito)
        {
            return NotFound(mensaje);
        }
        return Ok(mensaje);
    }
}
