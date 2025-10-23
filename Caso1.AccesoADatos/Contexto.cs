using Caso1.AccesoADatos.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso1.AccesoADatos
{
	public class Contexto : DbContext
	{
		public Contexto() : base("name=Contexto")
		{

		}

		public DbSet<ServiciosAD> Servicios { get; set; }
        public DbSet<CitasAD> Citas { get; set; }
    }
}
