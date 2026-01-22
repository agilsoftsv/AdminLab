using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Administracion;
using Blo.Laboratorio;
using Model;
using Ninject;
using Blo;
using System.Reflection;
using Web.Controllers;
using System.Linq.Expressions;
using Microsoft.Reporting.WebForms;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmCampaniasController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ICampaniasBlo _campaniasBlo { get; set; }
        [Inject]
        public ILaboratoriosBlo _laboratoriosBlo { get; set; }
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }


        public ActionResult Index()
        {
            ViewBag.laboratorio = _laboratoriosBlo.GetAll();
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetCampanias(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                Expression<Func<ADM_CAMPANIAS, bool>> condicion = p => searchString == null || searchString.Trim() == "" ? 1 == 1 : (p.PAT_TIPO_EXAMEN.NOMBRE + " " + p.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _campaniasBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction,condicion, true)
                    .Select(x => new {
                        x.ID,
                        x.ID_LABORATORIO,
                        LABORATORIO = x.ADM_LABORATORIOS.NOMBRE,
                        x.ID_TIPO_EXAMEN,
                        TIPO_EXAMEN = x.PAT_TIPO_EXAMEN.NOMBRE,
                        CANTIDAD_DISPONIBLE = x.CANTIDAD_TOTAL - x.PAT_EXAMENES.Count(),
                        x.CANTIDAD_TOTAL,
                        CANTIDAD_USADOS = x.PAT_EXAMENES.Count(),
                        x.DESCRIPCION,
                        x.ESTADO,
                        x.NOMBRE,
                        x.PRECIO_CONJUNTO,
                        x.PRECIO_UNITARIO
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
        public JsonResult Save(ADM_CAMPANIAS data)
        {
            ADM_CAMPANIAS Campanias = new ADM_CAMPANIAS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _campaniasBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Campanias = _campaniasBlo.GetById(data.ID);

                Campanias.ID_LABORATORIO = data.ID_LABORATORIO;
                Campanias.ID_TIPO_EXAMEN = data.ID_TIPO_EXAMEN;
                Campanias.NOMBRE = data.NOMBRE;
                Campanias.DESCRIPCION = data.DESCRIPCION;
                Campanias.CANTIDAD_TOTAL = data.CANTIDAD_TOTAL;
                Campanias.PRECIO_CONJUNTO = data.PRECIO_CONJUNTO;
                Campanias.PRECIO_UNITARIO = data.PRECIO_CONJUNTO / data.CANTIDAD_TOTAL;
                Campanias.ESTADO = data.ESTADO;

                _campaniasBlo.Save(Campanias);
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
                _campaniasBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _campaniasBlo.Remove(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public void Reporte()
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            try
            {
                var campanias = _SQLBDEntities.VIEW_CAMPANIAS.ToList();
                LoadReport("rptCampanias",
                            "PDF",
                            true,
                            parameters,
                            campanias,
                            "datos"
                            );
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }
    }
}
