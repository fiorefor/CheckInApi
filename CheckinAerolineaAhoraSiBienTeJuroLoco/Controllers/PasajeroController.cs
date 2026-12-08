using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PasajeroController : ControllerBase
{
    private readonly PasajeroService servicio;

    // constructor, se instancia cada vez que llega una peticion HTTP
    // el pasajeroService es inyectado por el framework de ASP.NET Core
    public PasajeroController(PasajeroService servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public ActionResult<List<Pasajero>> ObtenerTodos()
    {
        // Devuelve todos los pasajeros registrados.
        var pasajeros = servicio.ObtenerTodos();
        return Ok(pasajeros);
    }

    // obtiene un pasajero por su id, si no existe devuelve 404
    [HttpGet("{id:int}")]
    public ActionResult<Pasajero> ObtenerPorId(int id)
    {
        var pasajero = servicio.ObtenerPorId(id);
        if (pasajero == null)
        {
            return NotFound($"No se encontró un pasajero con el ID: {id}");
        }
        return Ok(pasajero);
    }

    // obtiene un pasajero por su documento, si no existe devuelve 404
    [HttpGet("documento/{documento}")]
    public ActionResult<Pasajero> ObtenerPorDocumento(string documento)
    {
        var pasajero = servicio.ObtenerPorDocumento(documento);
        if (pasajero == null)
        {
            return NotFound($"No se encontró un pasajero con el documento: {documento}");
        }
        return Ok(pasajero);
    }

    // agrega un nuevo pasajero
    [HttpPost]
    public ActionResult Agregar([FromBody] PasajeroRequest pasajero)
    {
        var (exito, mensaje) = servicio.Agregar(pasajero);
        if (!exito)
        {
            return BadRequest(mensaje); // Devuelve un error 400 si no se pudo agregar el pasajero
        }
        return StatusCode(201, mensaje); // Devuelve un código 201 (Created) si se agregó correctamente
    }

    // actualiza un pasajero existente
    [HttpPut("{id:int}")]
    public ActionResult Actualizar(int id, [FromBody] PasajeroRequest pasajero)
    {
        // Verifica si el pasajero con el ID proporcionado existe antes de intentar actualizarlo
        if (servicio.ObtenerPorId(id) == null)
        {
            return NotFound($"No existe un pasajero con el ID: {id}");
        }

        // Intenta actualizar el pasajero y devuelve el resultado
        var (exito, mensaje) = servicio.Actualizar(id, pasajero);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }

    // elimina un pasajero existente
    [HttpDelete("{id:int}")]
    public ActionResult Eliminar(int id)
    {
        // Verifica si el pasajero con el ID proporcionado existe antes de intentar eliminarlo
        if (servicio.ObtenerPorId(id) == null)
        {
            return NotFound($"No existe un pasajero con el ID: {id}");
        }

        // Intenta eliminar el pasajero y devuelve el resultado
        var (exito, mensaje) = servicio.Eliminar(id);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }
}
