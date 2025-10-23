using System.Data.Entity;
using EVALUACIONPROYECTOMVC.Models;


namespace EVALUACIONPROYECTOMVC.DATA
{
    public class ProyectoDbContext : DbContext
    {
        public ProyectoDbContext() : base("name=ProyectoDB") { }

        public DbSet<Proyecto> Proyectos { get; set; }
    }
}
