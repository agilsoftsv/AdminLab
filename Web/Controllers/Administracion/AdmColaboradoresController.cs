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
    public class AdmColaboradoresController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IColaboradoresBlo _colaboradoresBlo { get; set; }
        [Inject]
        public ISucursalBlo _sucursalesBlo { get; set; }
        [Inject]
        public ICargoColaboradorBlo _cargoColaboradorBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.sucursales = _sucursalesBlo.GetAll();
            ViewBag.cargoColaborador = _cargoColaboradorBlo.GetAll();
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetColaboradores(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _colaboradoresBlo.GetDatosGrid(out total, page, limit, sortBy, direction, true)
                .Select(x => new
                {
                    x.ID,
                    x.ID_CARGO,
                    x.ID_SUCURSAL,
                    x.DESCRIPCION,
                    CARGO = x.ADM_CARGO_COLABORADOR.NOMBRE,
                    SUCURSAL = x.ADM_SUCURSALES.NOMBRE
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
        public JsonResult Save(ADM_COLABORADORES data)
        {
            ADM_COLABORADORES Colaboradores = new ADM_COLABORADORES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _colaboradoresBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Colaboradores = _colaboradoresBlo.GetById(data.ID);

                Colaboradores.ID_SUCURSAL = data.ID_SUCURSAL;
                Colaboradores.ID_CARGO = data.ID_CARGO;
                Colaboradores.DESCRIPCION = data.DESCRIPCION;

                _colaboradoresBlo.Save(Colaboradores);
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
                _colaboradoresBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _colaboradoresBlo.Remove(id);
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
