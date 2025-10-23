using Servicios.Abstracciones.LogicaDeNegocio.Servicios.ListarServicios;
using Servicios.Abstracciones.LogicaDeNegocio.Servicios.CrearServicios;
using Servicios.Abstracciones.LogicaDeNegocio.Servicios.ObtenerServicioPorId;
using Servicios.Abstracciones.LogicaDeNegocio.Servicios.ActualizarServicio;
using Servicios.LogicaDeNegocio.Servicios.ListarServicios;
using Servicios.LogicaDeNegocio.Servicios.CrearServicios;
using Servicios.LogicaDeNegocio.Servicios.ObtenerServicioPorId;
using Servicios.LogicaDeNegocio.Servicios.ActualizarServicio;
using Servicios.Abstracciones.ModelosParaUI;

using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Servicios.UI.Controllers
{
    public class ServiciosController : Controller
    {
        private IListarServiciosLN _listarServicios;
        private ICrearServiciosLN _crearServicios;
        private IObtenerServicioPorIdLN _obtenerServicioPorId;
        private IActualizarServicioLN _actualizarServicio;

        public ServiciosController()
        {
            _listarServicios = new ListarServiciosLN();
            _crearServicios = new CrearServiciosLN();
            _obtenerServicioPorId = new ObtenerServicioPorIdLN();
            _actualizarServicio = new ActualizarServicioLN();
        }

        // GET: Servicios
        public ActionResult ListarServicios()
        {
            List<ServicioDto> laListaDeServicios = _listarServicios.Obtener();
            int i = 0;
            return View(laListaDeServicios);
        }

        // GET: Servicios/Create
        public ActionResult CrearServicios()
        {
            return View();
        }

        // POST: Servicios/Create
        [HttpPost]
        public ActionResult CrearServicios(ServicioDto elServicioCreado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    elServicioCreado.FechaDeRegistro = DateTime.Now;
                    elServicioCreado.Estado = true; // Activo por defecto
                    int cantidadDeRegistros = _crearServicios.Guardar(elServicioCreado);
                    return RedirectToAction("ListarServicios");
                }
                else
                {
                    return View(elServicioCreado);
                }
            }
            catch
            {
                return View(elServicioCreado);
            }
        }

        // GET: Servicios/Edit/5
        public ActionResult EditarServicios(int id)
        {
            ServicioDto elServicio = _obtenerServicioPorId.Obtener(id);
            return View(elServicio);
        }

        // POST: Servicios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarServicios(ServicioDto elServicio)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    elServicio.FechaDeModificacion = DateTime.Now;
                    int cantidadAfectada = _actualizarServicio.Actualizar(elServicio);
                    return RedirectToAction("ListarServicios");
                }
                else
                {
                    return View(elServicio);
                }
            }
            catch
            {
                return View(elServicio);
            }
        }
    }
}
