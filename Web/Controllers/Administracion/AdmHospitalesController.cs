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
    public class AdmHospitalesController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IHospitalesBlo _hospitalesBlo { get; set; }
        [Inject]
        public IPaisesBlo _paisesBlo { get; set; }
        [Inject]
        public IDepartamentosBlo _departamentoBlo { get; set; }
        [Inject]
        public IMunicipiosBlo _municipiosBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.pais = _paisesBlo.GetAll();
            ViewBag.departamento = _departamentoBlo.GetAll();
            ViewBag.municipio = _municipiosBlo.GetAll();
            return View();
        }

        [HttpGet]

        public JsonResult GetHospital(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _hospitalesBlo.GetHospitales(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult ValidaCod(string CODIGO)
        {
            bool valid = true;
            string message = "";

            if (_hospitalesBlo.GetCod(CODIGO).Any())
            {
                valid = false;
                message = "Ese codigo de Hospital ya existe";
            }

            return valid ? Json(new { valid }, JsonRequestBehavior.AllowGet)
                         : Json(new { valid, message }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// OBTENER DEPARTAMENTOS POR PAIS///
        /// </summary>
        /// <param name="pais"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DepartamentosXPais(int pais)
        {
            try
            {
                var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
                         .Where(x => x.ID_PAIS == pais)
                         .Select(x => new
                         {
                             x.ID,
                             x.DESCRIPCION
                         }).ToList();

                return Json(new { departamentos }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }


        /// <summary>
        /// OBTENER MUNICIPIOS POR DEPARTAMENTO /// 
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult MunicipiosXDepartamento(int depto)
        {
            try
            {
                var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
                         .Where(x => x.ID_DEPARTAMENTO == depto)
                         .Select(x => new
                         {
                             x.ID,
                             x.DESCRIPCION
                         }).ToList();

                return Json(new { municipios }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }

        /// <summary>
        /// OBTENER ANIDACION DE PAIS, DEPARTAMENTO, MUNICIPIO Y URBANIZACION ///
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>

        /// <returns></returns>
        [HttpPost]
        public JsonResult GetDetpMuni(int pais, int depto)
        {
            try
            {
                var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
                                     .Where(x => x.ID_PAIS == pais)
                                     .Select(x => new
                                     {
                                         x.ID,
                                         x.DESCRIPCION
                                     }).ToList();

                var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
                                 .Where(x => x.ID_DEPARTAMENTO == depto)
                                 .Select(x => new
                                 {
                                     x.ID,
                                     x.DESCRIPCION
                                 }).ToList();

                return Json(new { departamentos, municipios }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_HOSPITALES data)
        {
            ADM_HOSPITALES Hospitales = new ADM_HOSPITALES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                Hospitales.CODIGO = data.CODIGO;
                _hospitalesBlo.ValidarSave(data.ID);
                if (data.ID != 0)

                {
                    Hospitales = _hospitalesBlo.GetById(data.ID);
                    Hospitales.ACTUALIZADO_EN = DateTime.Now;
                    Hospitales.ACTUALIZADO_POR = GetUserInfo().ID;
                    
                }
                else
                {
                    Hospitales.CREADO_EN = DateTime.Now;
                    Hospitales.CREADO_POR = GetUserInfo().ID;
                    
                }                         
                Hospitales.NOMBRE = data.NOMBRE;
                Hospitales.ID_PAIS = data.ID_PAIS;
                Hospitales.ID_DEPARTAMENTO = data.ID_DEPARTAMENTO;
                Hospitales.ID_MUNICIPIO = data.ID_MUNICIPIO;
                Hospitales.DIRECCION = data.DIRECCION;                                                

                _hospitalesBlo.Save(Hospitales);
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
                _hospitalesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _hospitalesBlo.Remove(id);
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
