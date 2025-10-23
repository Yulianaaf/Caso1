using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso1.AccesoADatos.Modelos
{
    [Table("SERVICIOS")]
    public class ServiciosAD
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("DESCRIPCION")]
        public string Descripcion { get; set; }

        [Column("MONTO")]
        public decimal Monto { get; set; }

        [Column("IVA")]
        public decimal IVA { get; set; }

        [Column("ESPECIALIDAD")]
        public int Especialidad { get; set; }

        [Column("ESPECIALISTA")]
        public string Especialista { get; set; }

        [Column("CLINICA")]
        public string Clinica { get; set; }

        [Column("FECHA_REGISTRO")]
        public DateTime FechaDeRegistro { get; set; }

        [Column("FECHA_MODIFICACION")]
        public DateTime? FechaDeModificacion { get; set; }

        [Column("ESTADO")]
        public bool Estado { get; set; }
    }
}
