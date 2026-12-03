using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Api.Controllers;

[Route("pases-salida")]

public class PasesSalidaController : BaseApiController
{
    private readonly PasesSalidaRepository  pasesSalidaRepository;
    private readonly AlumnosRepository alumnosRepository;
    public PasesSalidaController(
        PasesSalidaRepository pasesSalidaRepository,
        AlumnosRepository alumnosRepository)
    {
        this.pasesSalidaRepository = pasesSalidaRepository;
        this.alumnosRepository = alumnosRepository;
    }

    [HttpGet("{numeroControl:long}")]
    public async Task<IActionResult> ConsultarPasesAlumno (long numeroControl)
    {
    // Validar que el alumno exista
    var alumno = await this.alumnosRepository.ObtenerAlumnoPorNumeroDeControl(numeroControl);
    if (alumno == null)
    {
        return NotFound($"No existe un alumno con número de control = {numeroControl}");
    }
     var pases = await this.pasesSalidaRepository.ListarPasesAlumno(numeroControl);
     return Ok(pases);
}

[HttpGet("{id}")]
public async Task<IActionResult> ConsultarPase(string id)
{
  ObjectId objectId = ObjectId.Parse(id);
  var pase = await this.pasesSalidaRepository.Consultar(objectId);

  if (pase == null)
    {
        return NotFound($"No existe un pase de salida con id = {id}");
    }
    return Ok(pase);
}

[HttpDelete("{id}")]
public async Task<IActionResult> EliminarPase(string id)
{
    ObjectId objectId = ObjectId.Parse(id);
    await this.pasesSalidaRepository.Eliminar(objectId);

    return NoContent();
}
[HttpPost]
public  async Task<IActionResult> CrearPase(PaseSalida pase)
{
   var alumno = await this.alumnosRepository.ObtenerAlumnoPorNumeroDeControl(pase.NumControl);
    if (alumno == null)
    {
        return NotFound($"No existe un alumno con número de control = {pase.NumControl}");
    }

    pase.Carrera = alumno.Carrera;
    pase.Grupo = alumno.Grupo;
    pase.Semestre = alumno.Semestre;

 await this.pasesSalidaRepository.Insertar(pase);
 return CreatedAtAction(nameof(ConsultarPase), 
    new { id = pase.Id.ToString()}, new {id = pase.Id.ToString()});
}

[HttpPatch("{id}")]
public async Task<IActionResult> ModificarPase(string id, PaseSalidaModificar info)
{
  ObjectId objectId = ObjectId.Parse(id);
  var pase = await this.pasesSalidaRepository.Consultar(objectId);

  if (pase == null)
    {
        return NotFound($"No existe un pase de salida con id = {id}");
    }

info.Id = objectId;

  await this.pasesSalidaRepository.Modificar(info);

    return NoContent();
}
}