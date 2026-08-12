using Microsoft.EntityFrameworkCore;
using ValidadorDocumentosIA.Models;

namespace ValidadorDocumentosIA.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<PlantillaDocumento> Plantillas => Set<PlantillaDocumento>();
    public DbSet<DocumentoPersona> Documentos => Set<DocumentoPersona>();
}