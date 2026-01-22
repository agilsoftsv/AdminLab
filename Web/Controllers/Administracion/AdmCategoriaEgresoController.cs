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
    public class AdmCategoriaEgresoController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ICategoriaEgresoBlo _categoriaEgresoBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetCategoriaEgreso(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _categoriaEgresoBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_CATEGORIA_EGRESO data)
        {
            ADM_CATEGORIA_EGRESO CategoriaEgreso = new ADM_CATEGORIA_EGRESO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _categoriaEgresoBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    CategoriaEgreso = _categoriaEgresoBlo.GetById(data.ID);

                CategoriaEgreso.CATEGORIA = data.CATEGORIA;
                CategoriaEgreso.DESCRIPCION = data.DESCRIPCION;

                _categoriaEgresoBlo.Save(CategoriaEgreso);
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
                _categoriaEgresoBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _categoriaEgresoBlo.Remove(id);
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
