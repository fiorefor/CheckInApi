using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EquipajeController : ControllerBase
{
    private readonly EquipajeService servicio;

    public EquipajeController(EquipajeService servicio)
    {
        this.servicio = servicio;
    }

    // obtiene todos los equipajes de un pasajero existente
    [HttpGet("{idPasajero:int}")]
    public ActionResult<List<Equipaje>> ObtenerEquipajes(int idPasajero)
    {
        var equipajes = servicio.ObtenerEquipajes(idPasajero);
        if (equipajes == null)
        {
            return NotFound($"No se encontró un pasajero con ID: {idPasajero}");
        }
        return Ok(equipajes);
    }

    // agrega un nuevo equipaje a un pasajero existente
    [HttpPost("{idPasajero:int}")]
    public ActionResult AgregarEquipaje(int idPasajero, [FromBody] EquipajeRequest datos)
    {
        var (exito, mensaje) = servicio.AgregarEquipaje(idPasajero, datos);
        if (!exito)
        {
            // si en el mensaje esta la palabra "inexistente", devuelve un 404 porque no se encontro
            if (mensaje.Contains("inexistente"))
            {
                return NotFound(mensaje);
            }
            return BadRequest(mensaje);
        }
        return StatusCode(201, mensaje);
    }

    // elimina un equipaje de un pasajero existente
    [HttpDelete("{idPasajero:int}/{idEquipaje:int}")]
    public ActionResult EliminarEquipaje(int idPasajero, int idEquipaje)
    {
        var (exito, mensaje) = servicio.EliminarEquipaje(idPasajero, idEquipaje);
        if (!exito)
        {
            return NotFound(mensaje);
        }
        return Ok(mensaje);
    }
}
