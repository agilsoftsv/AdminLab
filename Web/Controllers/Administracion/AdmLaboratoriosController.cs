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
   public class  AdmLaboratoriosController  : BaseController
   {
       /// <summary>
       /// instancia de la interfas para poder hacer el CRUD
       /// </summary>
       /// <returns></returns>
       [Inject]
       public ILaboratoriosBlo _laboratoriosBlo  { get; set; }
       
       public ActionResult Index()
       {
            return View();
       }
       
       /// <summary>
       /// Metodo para  llenar el grid 
        /// </summary>
       /// <returns></returns>
       [HttpGet]
       public JsonResult GetLaboratorios(int? page, int? limit, string sortBy, string direction, string searchString = null)
       {
           try
             {
                  int total = 0;
                  var records = _laboratoriosBlo.GetDatosGrid(out total, page, limit, sortBy, direction);
       
                  return Json(new { records, total }, JsonRequestBehavior.AllowGet);
              }
              catch (Exception ex)
              {
                  log.Error(ex);
                  throw new System.ArgumentException("Error obteniendo lista los datos");
              }
       }
       
       [HttpPost]
       public JsonResult Save(ADM_LABORATORIOS data)
       {
            ADM_LABORATORIOS Laboratorios = new ADM_LABORATORIOS();
            string mensaje = PropertiesBlo.msgExito;
            try
               {
                _laboratoriosBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                   Laboratorios = _laboratoriosBlo.GetById(data.ID);
       
                 Laboratorios.NOMBRE= data.NOMBRE;
        
             _laboratoriosBlo.Save(Laboratorios);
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
                 _laboratoriosBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                 _laboratoriosBlo.Remove(id);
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
