using Microsoft.AspNetCore.Mvc;
using apiConciertos.Repositories;

namespace apiConciertos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EventosController : ControllerBase
{
    private readonly EventosRepository _repository;

    public EventosController(EventosRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Obtiene todas las categorías de eventos
    /// </summary>
    [HttpGet("categorias")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var categorias = await _repository.ObtenerCategoriasAsync();
        return Ok(categorias);
    }

    /// <summary>
    /// Obtiene todos los eventos
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerEventos()
    {
        var eventos = await _repository.ObtenerEventosAsync();
        return Ok(eventos);
    }

    /// <summary>
    /// Obtiene eventos filtrados por categoría
    /// </summary>
    /// <param name="idCategoria">ID de la categoría</param>
    [HttpGet("categoria/{idCategoria}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerEventosPorCategoria(int idCategoria)
    {
        var eventos = await _repository.ObtenerEventosPorCategoriaAsync(idCategoria);
        return Ok(eventos);
    }
}
