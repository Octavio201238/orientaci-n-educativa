using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("videojuegos")]
public class VideojuegosController : ControllerBase
{
    private readonly VideojuegosRepository repository;

    public VideojuegosController(VideojuegosRepository repository) => this.repository = repository;

    [HttpGet]
    public async Task<ActionResult<List<Videojuego>>> Get() =>
        Ok(await repository.Listar());

    [HttpGet("{plataforma}")]
    public async Task<ActionResult<List<Videojuego>>> GetPorPlataforma(string plataforma)
    {
        var resultado = await repository.ListarPorPlataforma(plataforma);

        if (resultado.Count == 0)
            return NotFound(new { mensaje = $"No hay videojuegos para la plataforma {plataforma}." });

        return Ok(resultado);
    }
}