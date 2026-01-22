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

namespace View.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabTipoExamenController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.Monitor= _tipoExamenBlo.GetMonitor();

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetTipoExamen(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _tipoExamenBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        //[HttpGet]
        //public JsonResult GetMonitor()
        //{

        //    var dashbord = _tipoExamenBlo.GetMonitor();
            
        //    return Json(dashbord, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult _resumenCodigo(string codigoE)
        {
                       
            return View(_SQLBDEntities.VIEW_EXAMENES.AsNoTracking().Where(x => x.CODIGO == codigoE).FirstOrDefault());
        }


        [HttpPost]
        [ValidateInput(false)]
        public JsonResult Save(PAT_TIPO_EXAMEN data)
        {
            PAT_TIPO_EXAMEN TipoExamen = new PAT_TIPO_EXAMEN();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _tipoExamenBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    TipoExamen = _tipoExamenBlo.GetById(data.ID);

                TipoExamen.NOMBRE = data.NOMBRE;
                TipoExamen.CODIGO = data.CODIGO;
                TipoExamen.ACTIVO = data.ACTIVO;

                TipoExamen.CORRELATIVO = data.CORRELATIVO;
                TipoExamen.MACROSCOPICO = data.MACROSCOPICO;
                TipoExamen.MICROSCOPICO = data.MICROSCOPICO;
                TipoExamen.DIAGNOSTICO = data.DIAGNOSTICO;

                //if (!data.MACROSCOPICO)
                //    data.PLANTILLA_MACROSCOPICO = null;
                //if (!data.MICROSCOPICO)
                //    data.PLANTILLA_MICROSCOPICO = null;
                //if (!data.DIAGNOSTICO)
                //    data.PLANTILLA_DIAGNOSTICO = null;

                //TipoExamen.PLANTILLA_MACROSCOPICO = data.PLANTILLA_MACROSCOPICO;
                //TipoExamen.PLANTILLA_MICROSCOPICO = data.PLANTILLA_MICROSCOPICO;
                //TipoExamen.PLANTILLA_DIAGNOSTICO = data.PLANTILLA_DIAGNOSTICO;

                _tipoExamenBlo.Save(TipoExamen);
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
                _tipoExamenBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _tipoExamenBlo.Remove(id);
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
