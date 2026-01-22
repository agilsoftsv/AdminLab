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
    public class AdmCargoColaboradorController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public ICargoColaboradorBlo _cargoColaboradorBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetCargoColaborador(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _cargoColaboradorBlo.GetDatosGrid(out total, page, limit, sortBy, direction);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_CARGO_COLABORADOR data)
        {
            ADM_CARGO_COLABORADOR CargoColaborador = new ADM_CARGO_COLABORADOR();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _cargoColaboradorBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    CargoColaborador = _cargoColaboradorBlo.GetById(data.ID);

                CargoColaborador.NOMBRE = data.NOMBRE;

                _cargoColaboradorBlo.Save(CargoColaborador);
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
                _cargoColaboradorBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _cargoColaboradorBlo.Remove(id);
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
