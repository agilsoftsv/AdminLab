using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ninject;
using Model;
using Blo.Laboratorio;

namespace Web.Controllers
{
    [NoCache]
    [Autorizacion]
    public class HomeController : BaseController
    {

        [Inject]
        public INotificacionesBlo _notificacionesBlo { get; set; }
        public IExamenesBlo _examenesBlo { get; set; }

        public HomeController(IExamenesBlo examenesBlo)
        {
            _examenesBlo = examenesBlo;
        }

        public ActionResult Index()
        {
            
            Session["total"] = _notificacionesBlo.CountNotasbyID(GetUserInfo().ID);
            return View();
        }

        [HttpPost]
        public JsonResult LoadSesion()
        {
            int id = 0;

            try
            {
                id = GetUserInfo().ID;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener cantidad de personas en listas");
            }

            return Json(new { id }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult DashboardExamenXTipo()
        {

         var dashbord=   _examenesBlo.GetCantidadExamenesPorTipo();


            return Json(dashbord, JsonRequestBehavior.AllowGet);
        }
    }
}