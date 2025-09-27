using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using System.Linq;

public class InmuebleController : Controller
{
    private readonly ApplicationDbContext _context;

    public InmuebleController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Catalogo(string ciudad, TipoInmueble? tipo, decimal? precioMin, decimal? precioMax, int? dormitorios)
    {
        var inmuebles = _context.Inmuebles.Where(i => i.Activo);

        if (!string.IsNullOrEmpty(ciudad))
            inmuebles = inmuebles.Where(i => i.Ciudad == ciudad);

        if (tipo.HasValue)
            inmuebles = inmuebles.Where(i => i.Tipo == tipo);

        if (precioMin.HasValue)
            inmuebles = inmuebles.Where(i => i.Precio >= precioMin);

        if (precioMax.HasValue)
            inmuebles = inmuebles.Where(i => i.Precio <= precioMax);

        if (dormitorios.HasValue)
            inmuebles = inmuebles.Where(i => i.Dormitorios >= dormitorios);

        return View(inmuebles.ToList());
    }

    public IActionResult Detalle(int id)
    {
        var inmueble = _context.Inmuebles.FirstOrDefault(i => i.Id == id);
        if (inmueble == null) return NotFound();
        return View(inmueble);
    }
}
