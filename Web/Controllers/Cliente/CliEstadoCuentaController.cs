using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web.Controllers.Cliente
{

    [NoCache]
    [Autorizacion]
    public class CliEstadoCuentaController : BaseController
    {
        // GET: CliEstadoCuenta
        public ActionResult Index()
        {

            ViewBag.ID_CLIENTE = GetUserInfo().ID_DOCTOR;
            return View();
        }
        public ActionResult _DatosTabla()
        {
            var FechaFin = DateTime.Now;
            var dia = FechaFin.Day;
            var mes = FechaFin.Month;
            var anio = FechaFin.Year;
            var Date = FechaFin.Date.ToString("dd-MM-yyyy");
            var fecha = dia + "-" + mes + "-" + anio;
            // ViewBag.estadoCuenta = _SQLBDEntities.FN_ESTADO_CUENTA(DateTime.Parse(fecha), GetUserInfo().ID_DOCTOR).ToList();
            ViewBag.estadoCuenta = _SQLBDEntities.FN_ESTADO_CUENTA(FechaFin, GetUserInfo().ID_DOCTOR).ToList();

            return PartialView();
        }

    }
}