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

namespace View.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabPacientesController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IPacientesBlo _pacientesBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetPacientes(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _pacientesBlo.GetPacientes(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(PAT_PACIENTES data)
        {
            PAT_PACIENTES Pacientes = new PAT_PACIENTES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _pacientesBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Pacientes = _pacientesBlo.GetById(data.ID);

                Pacientes.NOMBRE = data.NOMBRE;
                Pacientes.SEXO = data.SEXO;
                Pacientes.EDAD = data.EDAD;

                _pacientesBlo.Save(Pacientes);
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
                _pacientesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _pacientesBlo.Remove(id);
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
