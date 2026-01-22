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
    public class AdmMunicipiosController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IMunicipiosBlo _municipiosBlo { get; set; }
        [Inject]
        public IDepartamentosBlo _departamentosBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.departamentos = _departamentosBlo.GetAll();
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetMunicipios(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                //int total = 0;
                //var records = _municipiosBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                int total;
                int start = (page.Value - 1) * limit.Value;
                var records =_municipiosBlo.GetAll(true)
                            .Select(x => new
                            {
                                x.ID,
                                x.ID_DEPARTAMENTO,
                                x.DESCRIPCION,                                
                                DEPARTAMENTO = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS.Where(z => z.ID == x.ID_DEPARTAMENTO).Select(z => z.DESCRIPCION)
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
        public JsonResult Save(ADM_CAT_MUNICIPIOS data)
        {
            ADM_CAT_MUNICIPIOS Municipios = new ADM_CAT_MUNICIPIOS();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _municipiosBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Municipios = _municipiosBlo.GetById(data.ID);

                Municipios.ID_DEPARTAMENTO = data.ID_DEPARTAMENTO;
                Municipios.DESCRIPCION = data.DESCRIPCION;

                _municipiosBlo.Save(Municipios);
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
                _municipiosBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _municipiosBlo.Remove(id);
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
