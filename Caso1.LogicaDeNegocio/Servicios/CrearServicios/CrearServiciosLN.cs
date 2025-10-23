using Caso1.Abstracciones.LogicaDeNegocio.Servicios.CrearServiciosLN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso1.LogicaDeNegocio.Servicios.CrearServicios
{
    public class CrearServicioLN : ICrearServiciosLN
    {
        private ICrearServicioAD _crearServicioAD;
        private IFecha _fecha;

        public CrearServicioLN()
        {
            _crearServicioAD = new CrearServicioAD();
            _fecha = new Fecha();
        }

        public async Task<int> Guardar(ServiciosDto elServicio)
        {
            // Se asigna la fecha actual según la zona horaria
            elServicio.FechaDeRegistro = _fecha.ObtenerFechaSegunZona();

            // Se establece el estado activo por defecto al registrar
            elServicio.Estado = EstadosDeServicio.activo;

            // Se validan campos obligatorios antes de guardar
            if (string.IsNullOrWhiteSpace(elServicio.Nombre))
                throw new ArgumentException("El nombre del servicio es obligatorio.");

            if (string.IsNullOrWhiteSpace(elServicio.Descripcion))
                throw new ArgumentException("La descripción del servicio es obligatoria.");

            if (elServicio.Monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero.");

            if (elServicio.IVA < 0)
                throw new ArgumentException("El IVA no puede ser negativo.");

            if (string.IsNullOrWhiteSpace(elServicio.Especialista))
                throw new ArgumentException("El especialista es obligatorio.");

            if (string.IsNullOrWhiteSpace(elServicio.Clinica))
                throw new ArgumentException("La clínica es obligatoria.");

            // Se envía al acceso a datos
            int cantidadDeResultados = await _crearServicioAD.Guardar(elServicio);
            return cantidadDeResultados;
        }
    }
}
