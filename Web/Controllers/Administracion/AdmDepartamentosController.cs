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
using Dao;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmDepartamentosController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IDepartamentosBlo _departamentosBlo { get; set; }
        [Inject]
        public IPaisesBlo _paisBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.paises = _paisBlo.GetAll();
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetDepartamentos(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                //int total = 0;
                // var records = _departamentosBlo.GetDatosGrid(out total, page, limit, sortBy, direction);
                int total;
                int start = (page.Value - 1) * limit.Value;
                var records = _departamentosBlo.GetAll(true)
                            .Select(x=>new
                            {   x.ID,
                                x.ID_PAIS,
                                x.DESCRIPCION,
                                PAIS = _SQLBDEntities.ADM_CAT_PAISES.Where(z => z.ID == x.ID_PAIS).Select(z => z.DESCRIPCION)
                            }).AsQueryable();


                total = records.Count();
                records = SortHelper.OrdenarGrid(records, sortBy, direction).Skip(start).Take(limit.Value);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_CAT_DEPARTAMENTOS data)
        {
            ADM_CAT_DEPARTAMENTOS Departamentos = new ADM_CAT_DEPARTAMENTOS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _departamentosBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Departamentos = _departamentosBlo.GetById(data.ID);

                Departamentos.ID_PAIS = data.ID_PAIS;
                Departamentos.DESCRIPCION = data.DESCRIPCION;

                _departamentosBlo.Save(Departamentos);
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
                _departamentosBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _departamentosBlo.Remove(id);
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
