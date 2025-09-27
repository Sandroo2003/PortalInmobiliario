using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PortalInmobiliario.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Inmueble> Inmuebles { get; set; }
    public DbSet<Visita> Visitas { get; set; }
    public DbSet<Reserva> Reservas { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

    builder.Entity<Inmueble>().HasData(
        new Inmueble
        {
            Id = 1,
            Codigo = "DEP001",
            Titulo = "Departamento moderno en Miraflores",
            Imagen = "dep1.jpg",
            Tipo = TipoInmueble.Departamento,
            Ciudad = "Lima",
            Direccion = "Av. Larco 123",
            Dormitorios = 2,
            Banos = 2,
            MetrosCuadrados = 80,
            Precio = 350000,
            Activo = true
        },
        new Inmueble
        {
            Id = 2,
            Codigo = "CAS002",
            Titulo = "Casa familiar en Ica",
            Imagen = "casa1.jpg",
            Tipo = TipoInmueble.Casa,
            Ciudad = "Ica",
            Direccion = "Jr. San Martín 456",
            Dormitorios = 3,
            Banos = 2,
            MetrosCuadrados = 120,
            Precio = 280000,
            Activo = true
        },
        new Inmueble
        {
            Id = 3,
            Codigo = "OFI003",
            Titulo = "Oficina en San Isidro",
            Imagen = "ofi1.jpg",
            Tipo = TipoInmueble.Oficina,
            Ciudad = "Lima",
            Direccion = "Calle Los Laureles 789",
            Dormitorios = 0,
            Banos = 1,
            MetrosCuadrados = 60,
            Precio = 150000,
            Activo = true
        },
        new Inmueble
        {
            Id = 4,
            Codigo = "LOC004",
            Titulo = "Local comercial en Chincha",
            Imagen = "local1.jpg",
            Tipo = TipoInmueble.Local,
            Ciudad = "Ica",
            Direccion = "Av. Principal 321",
            Dormitorios = 0,
            Banos = 1,
            MetrosCuadrados = 100,
            Precio = 200000,
            Activo = true
        }
    );
}



}
