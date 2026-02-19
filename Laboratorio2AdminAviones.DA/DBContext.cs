using Laboratorio2AdminAviones.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Laboratorio2AdminAviones.DA
{
    public class DBContexto : DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options)
            : base(options)
        {
        }

        public DbSet<Avion> Aviones { get; set; }
    }
}
