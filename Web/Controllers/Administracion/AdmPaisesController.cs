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
    public class AdmPaisesController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IPaisesBlo _paisesBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetPaises(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _paisesBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_CAT_PAISES data)
        {
            ADM_CAT_PAISES Paises = new ADM_CAT_PAISES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _paisesBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Paises = _paisesBlo.GetById(data.ID);

                Paises.DESCRIPCION = data.DESCRIPCION;

                _paisesBlo.Save(Paises);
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
                _paisesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _paisesBlo.Remove(id);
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
