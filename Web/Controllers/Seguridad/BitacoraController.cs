using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Blo.Seguridad;
using Blo;
using Web.Controllers;

namespace View.Controllers.Seguridad
{
    [NoCache] 
    [Autorizacion]
    public class BitacoraController : BaseController
    {
        private readonly IBitacoraBlo _bitacoraBlo;

        public BitacoraController(IBitacoraBlo bitacoraBlo)
        {         
            _bitacoraBlo = bitacoraBlo;
        }
        
        public ActionResult Index()
        {
            ViewBag.fechaIni = DateTime.Now.ToString("dd/MM/yyyy");
            ViewBag.fechaFin = DateTime.Now.ToString("dd/MM/yyyy");
            ViewBag.top = 100;

            return View();
        }

        public ActionResult _DatosTabla(DateTime fechaIni, DateTime fechaFin,int top)
        {
            List< SEG_LOG_AUDITORIA > listaDatos= _bitacoraBlo.GetBitacoraByfecha(fechaIni, fechaFin.AddHours(23),top);
            return PartialView("~/Views/Bitacora/_DatosTabla.cshtml", listaDatos);
        }

        
        [HttpGet]
        public JsonResult GetBitacora(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _bitacoraBlo.GetBitacora(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }
    }
}