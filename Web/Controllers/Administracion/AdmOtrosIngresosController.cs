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
    public class AdmOtrosIngresosController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IOtrosIngresosBlo _otrosIngresosBlo { get; set; }
        [Inject]
        public IMetodoPagoBlo _metodoPagoBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.metodoPago = _metodoPagoBlo.GetAll();
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetOtrosIngresos(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;

                Expression<Func<ADM_OTROS_INGRESOS, bool>> condicion = p => searchString == null || searchString.Trim() == "" ? 1 == 1 : (p.CONCEPTO).ToUpper().Contains(searchString.Trim().ToUpper());

                var records = _otrosIngresosBlo.GetDatosGridSearch(out total, page, limit, sortBy, direction, condicion)
                    .Select(x => new
                    {
                        x.ID,
                        x.ID_METODO_PAGO,
                        x.CONCEPTO,
                        x.MONTO,
                        x.FECHA_INGRESO,
                        METODO = _SQLBDEntities.ADM_METODO_PAGO.Where(z => z.ID == x.ID_METODO_PAGO).Select(z => z.NOMBRE)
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
        public JsonResult Save(ADM_OTROS_INGRESOS data)
        {
            ADM_OTROS_INGRESOS OtrosIngresos = new ADM_OTROS_INGRESOS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _otrosIngresosBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                { 
                    OtrosIngresos = _otrosIngresosBlo.GetById(data.ID);

                OtrosIngresos.ACTUALIZADO_EN = DateTime.Now;
                OtrosIngresos.ACTUALIZADO_POR = GetUserInfo().ID;
                }
                else
                {
                  
                    OtrosIngresos.CREADO_EN = DateTime.Now;
                    OtrosIngresos.CREADO_POR = GetUserInfo().ID;
                }

                OtrosIngresos.ID_METODO_PAGO = data.ID_METODO_PAGO;
                OtrosIngresos.CONCEPTO = data.CONCEPTO;
                OtrosIngresos.MONTO = data.MONTO;
                OtrosIngresos.FECHA_INGRESO = data.FECHA_INGRESO;


                _otrosIngresosBlo.Save(OtrosIngresos);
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
                _otrosIngresosBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _otrosIngresosBlo.Remove(id);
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
