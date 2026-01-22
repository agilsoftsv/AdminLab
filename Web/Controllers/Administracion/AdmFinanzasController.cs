using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web.Controllers.Administracion
{

    [NoCache]
    [Autorizacion]
    public class AdmFinanzasController : BaseController
    {
        // GET: AdmFinanzas
        public ActionResult Index()
        {
            

            return View();
        }
        public ActionResult _DatosTabla(DateTime fechaIni, DateTime fechaFin)
        {

            fechaFin = fechaFin.AddDays(1).AddSeconds(-3);

            ViewBag.ingresos = _SQLBDEntities.FN_INGRESOS_EN_RANGO(fechaIni, fechaFin).ToList();
            ViewBag.ingresos_fuera = _SQLBDEntities.FN_INGRESOS_FUERA_RANGO(fechaIni, fechaFin).ToList();
            ViewBag.otros_ingresos = _SQLBDEntities.FN_OTROS_INGRESOS_RANGO(fechaIni, fechaFin).ToList();
            ViewBag.egresos = _SQLBDEntities.FN_EGRESOS_RANGO(fechaIni, fechaFin).ToList();
            ViewBag.balanceIE = _SQLBDEntities.FN_BALANCE_INGRESOS(fechaIni, fechaFin).ToList();
            ViewBag.pendientes=_SQLBDEntities.FN_PENDIENTES_EN_RANGO(fechaIni, fechaFin).ToList();
            return PartialView();
        }

    }
}