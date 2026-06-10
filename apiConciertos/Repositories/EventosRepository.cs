using Microsoft.EntityFrameworkCore;
using apiConciertos.Data;
using apiConciertos.Models;

namespace apiConciertos.Repositories;

public class EventosRepository
{
    private readonly ConciertosContext _context;

    public EventosRepository(ConciertosContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> ObtenerCategoriasAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<List<Evento>> ObtenerEventosAsync()
    {
        return await _context.Eventos
            .Include(e => e.Categoria)
            .ToListAsync();
    }

    public async Task<List<Evento>> ObtenerEventosPorCategoriaAsync(int idCategoria)
    {
        return await _context.Eventos
            .Include(e => e.Categoria)
            .Where(e => e.IdCategoria == idCategoria)
            .ToListAsync();
    }
}
