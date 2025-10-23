using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios.Abstracciones.ModelosParaUI
{
    public class ServicioDto
    {
        public int Id { get; set; }

        [DisplayName("Nombre del servicio")]
        [Required(ErrorMessage = "El nombre del servicio es obligatorio")]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [DisplayName("Descripción")]
        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MaxLength(200)]
        public string Descripcion { get; set; }

        [DisplayName("Monto")]
        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, 9999999.99, ErrorMessage = "Debe ingresar un monto válido")]
        public decimal Monto { get; set; }

        [DisplayName("IVA")]
        [Required(ErrorMessage = "El IVA es obligatorio")]
        [Range(0.00, 100.00, ErrorMessage = "Debe ingresar un IVA válido")]
        public decimal IVA { get; set; }

        [DisplayName("Especialidad")]
        [Required(ErrorMessage = "Debe seleccionar una especialidad")]
        public int Especialidad { get; set; }

        [DisplayName("Especialidad (en texto)")]
        public string EspecialidadProsa
        {
            get
            {
                switch (Especialidad)
                {
                    case 1: return "Medicina General";
                    case 2: return "Imagenología";
                    case 3: return "Microbiología";
                    default: return "Desconocida";
                }
            }
        }

        [DisplayName("Especialista")]
        [Required(ErrorMessage = "El nombre del especialista es obligatorio")]
        [MaxLength(200)]
        public string Especialista { get; set; }

        [DisplayName("Clínica")]
        [Required(ErrorMessage = "El nombre de la clínica es obligatorio")]
        [MaxLength(100)]
        public string Clinica { get; set; }

        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [DisplayName("Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }

        [DisplayName("Estado (1 – Activo, 0 – Inactivo)")]
        public bool Estado { get; set; }
    }
}

