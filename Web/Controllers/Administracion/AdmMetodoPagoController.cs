using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Administracion;
using Model;
using Ninject;
using Blo;
using System.Reflection;
using Web.Controllers;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmMetodoPagoController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IMetodoPagoBlo _metodoPagoBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetMetodoPago(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _metodoPagoBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_METODO_PAGO data)
        {
            ADM_METODO_PAGO MetodoPago = new ADM_METODO_PAGO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _metodoPagoBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    MetodoPago = _metodoPagoBlo.GetById(data.ID);

                MetodoPago.NOMBRE = data.NOMBRE;

                _metodoPagoBlo.Save(MetodoPago);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _metodoPagoBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _metodoPagoBlo.Remove(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }


    }
}
