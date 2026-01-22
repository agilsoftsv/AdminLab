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
    public class LabExamenPlantillaController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IExamenesPlantillasBlo _examenPlantillaBlo { get; set; }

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
        public JsonResult GetExamenesPlantillas(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                Expression<Func<PAT_EXAMENES_PLANTILLAS, bool>> condicion = p => searchString == null || searchString.Trim() == "" ? 1 == 1 : (p.NOMBRE_PLANTILLA).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _examenPlantillaBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction, condicion).
                    Select(x => new
                    {
                        x.ID,
                        x.NOMBRE_PLANTILLA,
                        x.ID_EXAMEN,
                        EXAMEN = _SQLBDEntities.PAT_TIPO_EXAMEN.AsNoTracking().Where(e => e.ID == x.ID_EXAMEN).FirstOrDefault().NOMBRE,
                        x.TIPO_PLANTILLA,
                        x.PLANTILLA
                    });
                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public JsonResult Save(PAT_EXAMENES_PLANTILLAS data)
        {
            PAT_EXAMENES_PLANTILLAS ExamenPlantilla = new PAT_EXAMENES_PLANTILLAS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _examenPlantillaBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    ExamenPlantilla = _examenPlantillaBlo.GetById(data.ID);

                ExamenPlantilla.ID_EXAMEN = data.ID_EXAMEN;
                ExamenPlantilla.NOMBRE_PLANTILLA = data.NOMBRE_PLANTILLA;
                ExamenPlantilla.TIPO_PLANTILLA = data.TIPO_PLANTILLA;
                ExamenPlantilla.PLANTILLA = data.PLANTILLA;                               

                _examenPlantillaBlo.Save(ExamenPlantilla);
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
                _examenPlantillaBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _examenPlantillaBlo.Remove(id);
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
