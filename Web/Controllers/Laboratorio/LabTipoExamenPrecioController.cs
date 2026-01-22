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
    public class LabTipoExamenPrecioController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ITipoExamenPrecioBlo _tipoExamenPrecioBlo { get; set; }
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
        public JsonResult GetTipoExamenPrecio(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                Expression<Func<PAT_TIPO_EXAMEN_PRECIOS, bool>> condicion = p => searchString == null  ||  searchString.Trim() == "" ? 1 == 1 : (p.PAT_TIPO_EXAMEN.NOMBRE + " " + p.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _tipoExamenPrecioBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction, condicion, true).
                    Select(x=> new { x.ID,x.ID_TIPO_EXAMEN,x.NOMBRE,x.PRECIO,x.PREDETERMINADO,TIPO_EXAMEN = x.PAT_TIPO_EXAMEN.NOMBRE});

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(PAT_TIPO_EXAMEN_PRECIOS data)
        {
            PAT_TIPO_EXAMEN_PRECIOS TipoExamenPrecio = new PAT_TIPO_EXAMEN_PRECIOS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _tipoExamenPrecioBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    TipoExamenPrecio = _tipoExamenPrecioBlo.GetById(data.ID);

                TipoExamenPrecio.ID_TIPO_EXAMEN = data.ID_TIPO_EXAMEN;
                TipoExamenPrecio.NOMBRE = data.NOMBRE;
                TipoExamenPrecio.PRECIO = data.PRECIO;
                TipoExamenPrecio.PREDETERMINADO = data.PREDETERMINADO;

                _tipoExamenPrecioBlo.Save(TipoExamenPrecio);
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
                _tipoExamenPrecioBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _tipoExamenPrecioBlo.Remove(id);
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
