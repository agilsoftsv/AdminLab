using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Blo.Administracion;
using Blo;
using System.Data;
using Dao;

namespace Web.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmSucursalesController : BaseController
    {
        private readonly ISucursalBlo _sucursalBlo;

        public AdmSucursalesController(ISucursalBlo sucursalBlo)
        {
            _sucursalBlo = sucursalBlo;
        }

        // GET: Sucursal
        public ActionResult Index()
        {
            ViewBag.Paises = _SQLBDEntities.ADM_CAT_PAISES.AsNoTracking().ToList();

            return View();
        }

        [HttpGet]
       
        public JsonResult GetSucursal(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {                
                int total = 0;
                var records=_sucursalBlo.GetSucursales(out total, page, limit, sortBy, direction, searchString);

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

            if (_sucursalBlo.GetCod(CODIGO).Any())
            {
                valid = false;
                message = "Ese codigo de Sucursal ya existe";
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
        public JsonResult Save(ADM_SUCURSALES data)
        {
            ADM_SUCURSALES sucursal = new ADM_SUCURSALES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _sucursalBlo.ValidarSave(data.ID);

                sucursal.CODIGO = data.CODIGO;

                if (data.ID != 0)
                    sucursal = _sucursalBlo.GetById(data.ID);

                
                sucursal.NOMBRE = data.NOMBRE;
                sucursal.CORREO = data.CORREO;
                sucursal.TELEFONO = data.TELEFONO;
                sucursal.ID_PAIS = data.ID_PAIS;
                sucursal.ID_DEPARTAMENTO = data.ID_DEPARTAMENTO;
                sucursal.ID_MUNICIPIO = data.ID_MUNICIPIO;
                sucursal.DIRECCION = data.DIRECCION;

                _sucursalBlo.Save(sucursal);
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
                _sucursalBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _sucursalBlo.Remove(id);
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