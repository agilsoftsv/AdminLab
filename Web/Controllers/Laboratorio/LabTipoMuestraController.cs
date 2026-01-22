using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Laboratorio;
using Model;
using Ninject;
using Blo;
using System.Reflection;
using Web.Controllers;
using System.Linq.Expressions;

namespace View.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabTipoMuestraController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ITipoMuestraBlo _tipoMuestraBlo { get; set; }
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetTipoMuestra(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                Expression<Func<PAT_TIPO_MUESTRA, bool>> condicion = p => searchString == null || searchString.Trim() == "" ? 1 == 1 : (p.PAT_TIPO_EXAMEN.NOMBRE + " " + p.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _tipoMuestraBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction, condicion, true).
                    Select(x=> new {x.ID,x.ID_TIPO_EXAMEN,x.NOMBRE, TIPO_EXAMEN = x.PAT_TIPO_EXAMEN.NOMBRE,x.PRECIO });

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(PAT_TIPO_MUESTRA data)
        {
            PAT_TIPO_MUESTRA TipoMuestra = new PAT_TIPO_MUESTRA();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _tipoMuestraBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    TipoMuestra = _tipoMuestraBlo.GetById(data.ID);

                TipoMuestra.NOMBRE = data.NOMBRE;
                TipoMuestra.ID_TIPO_EXAMEN = data.ID_TIPO_EXAMEN;
                TipoMuestra.PRECIO = data.PRECIO;

                _tipoMuestraBlo.Save(TipoMuestra);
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
                _tipoMuestraBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _tipoMuestraBlo.Remove(id);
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
