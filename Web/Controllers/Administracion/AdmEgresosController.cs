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
using System.Linq.Expressions;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmEgresosController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IEgresosBlo _egresosBlo { get; set; }
        [Inject]
        public ICategoriaEgresoBlo _categoriaEgresoBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.categorias = _categoriaEgresoBlo.GetAll();
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetEgresos(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total=0;
 
                Expression<Func<ADM_EGRESOS, bool>> condicion = p => searchString == null || searchString.Trim() == "" ? 1 == 1 : (p.DESCRIPCION).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _egresosBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction, condicion)
                    .Select(x => new
                    {
                        x.ID,
                        x.ID_CATEGORIA_EGRESO,
                        x.DESCRIPCION,
                        x.COSTO,
                        x.FECHA_EGRESO,
                        TIPO = _SQLBDEntities.ADM_CATEGORIA_EGRESO.Where(Z => Z.ID == x.ID_CATEGORIA_EGRESO).Select(Z => Z.CATEGORIA)
                    }).AsQueryable();


                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_EGRESOS data)
        {
            ADM_EGRESOS Egresos = new ADM_EGRESOS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _egresosBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                {
                    Egresos = _egresosBlo.GetById(data.ID);
                    Egresos.ACTUALIZADO_EN = DateTime.Now;
                    Egresos.ACTUALIZADO_POR = GetUserInfo().ID;
                }
                else
                {
                    Egresos.CREADO_EN = DateTime.Now;
                    Egresos.CREADO_POR = GetUserInfo().ID;
                }
                Egresos.ID_CATEGORIA_EGRESO = data.ID_CATEGORIA_EGRESO;
                Egresos.DESCRIPCION = data.DESCRIPCION;
                Egresos.COSTO = data.COSTO;
                Egresos.FECHA_EGRESO = data.FECHA_EGRESO;                               

                _egresosBlo.Save(Egresos);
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
                _egresosBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _egresosBlo.Remove(id);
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
