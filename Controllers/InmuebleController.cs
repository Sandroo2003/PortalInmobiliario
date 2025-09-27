using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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

    // PASO 4: ACCIÓN DETALLE MODIFICADA
    public IActionResult Detalle(int id)
    {
        var inmueble = _context.Inmuebles.FirstOrDefault(i => i.Id == id);
        if (inmueble == null) return NotFound();
        
        // Verificar reserva activa para mostrar/ocultar botón
        var tieneReservaActiva = _context.Reservas
            .Any(r => r.InmuebleId == id && r.FechaExpiracion > DateTime.Now);
        
        ViewBag.TieneReservaActiva = tieneReservaActiva;
        return View(inmueble);
    }

    // PASO 2: ACCIÓN AGENDAR VISITA
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AgendarVisita(int inmuebleId, DateTime fechaInicio, DateTime fechaFin, string notas)
    {
        try
        {
            // Validaciones básicas
            if (fechaInicio >= fechaFin)
            {
                TempData["Error"] = "La fecha de inicio debe ser menor que la fecha de fin.";
                return RedirectToAction("Detalle", new { id = inmuebleId });
            }

            // Validar horario laboral (08:00 - 19:00)
            if (fechaInicio.Hour < 8 || fechaFin.Hour > 19 || fechaInicio.Hour >= 19)
            {
                TempData["Error"] = "Las visitas deben ser entre 08:00 y 19:00.";
                return RedirectToAction("Detalle", new { id = inmuebleId });
            }

            // Validar que no sean fines de semana
            if (fechaInicio.DayOfWeek == DayOfWeek.Saturday || fechaInicio.DayOfWeek == DayOfWeek.Sunday ||
                fechaFin.DayOfWeek == DayOfWeek.Saturday || fechaFin.DayOfWeek == DayOfWeek.Sunday)
            {
                TempData["Error"] = "Las visitas solo pueden agendarse de lunes a viernes.";
                return RedirectToAction("Detalle", new { id = inmuebleId });
            }

            // Validar que el inmueble existe
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            if (inmueble == null)
            {
                TempData["Error"] = "Inmueble no encontrado.";
                return RedirectToAction("Catalogo");
            }

            // Validar que no hay visitas solapadas
            var visitaSolapada = await _context.Visitas
                .AnyAsync(v => v.InmuebleId == inmuebleId && 
                              v.Estado != EstadoVisita.Cancelada &&
                              v.FechaInicio < fechaFin && 
                              v.FechaFin > fechaInicio);

            if (visitaSolapada)
            {
                TempData["Error"] = "Ya existe una visita agendada en ese horario. Por favor elija otro horario.";
                return RedirectToAction("Detalle", new { id = inmuebleId });
            }

            // Crear la visita
            var visita = new Visita
            {
                InmuebleId = inmuebleId,
                UsuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = EstadoVisita.Solicitada,
                Notas = notas
            };

            _context.Visitas.Add(visita);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Visita agendada correctamente para el {fechaInicio:dd/MM/yyyy} de {fechaInicio:HH:mm} a {fechaFin:HH:mm}";
            return RedirectToAction("Detalle", new { id = inmuebleId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al agendar la visita: " + ex.Message;
            return RedirectToAction("Detalle", new { id = inmuebleId });
        }
    }

    // PASO 5: ACCIÓN RESERVAR
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CrearReserva(int inmuebleId)
    {
        try
        {
            // Validar que el inmueble existe
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            if (inmueble == null)
            {
                TempData["Error"] = "Inmueble no encontrado.";
                return RedirectToAction("Catalogo");
            }

            // Validar que no existe reserva activa
            var reservaActiva = await _context.Reservas
                .AnyAsync(r => r.InmuebleId == inmuebleId && 
                              r.FechaExpiracion > DateTime.Now);

            if (reservaActiva)
            {
                TempData["Error"] = "Este inmueble ya tiene una reserva activa.";
                return RedirectToAction("Detalle", new { id = inmuebleId });
            }

            // Crear la reserva (48 horas)
            var reserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Reserva creada exitosamente. Válida hasta el {reserva.FechaExpiracion:dd/MM/yyyy HH:mm}";
            return RedirectToAction("Detalle", new { id = inmuebleId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al crear la reserva: " + ex.Message;
            return RedirectToAction("Detalle", new { id = inmuebleId });
        }
    }
}