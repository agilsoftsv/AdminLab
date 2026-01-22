using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Ninject;
using Blo;
using Dao;
using System.Globalization;

namespace Web.Controllers.Administracion
{

    [NoCache]
    [Autorizacion]
    public class AdmDashboardsController : BaseController
    {
        // GET: AdmDashboards
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult DashParetoPagosPendientes()
        {

            var paretoDash = _SQLBDEntities.VIEW_PARETO_PAGOS_PENDIENTES.AsNoTracking().ToList();

            return Json(paretoDash, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
       public JsonResult DashComparativoPagosDosMesAno()
        {

            var DashActualAnteriorAnoMes = _SQLBDEntities.VIEW_DASH_ACTUAL_ANTERIOR.Select(x => new { x.MES, x.CONTADOR, x.VALOR }).ToList();

            return Json(DashActualAnteriorAnoMes, JsonRequestBehavior.AllowGet);
       }

        [HttpGet]
        public JsonResult DashComparativoMes()
        {

            DateTime fechaActual = DateTime.Now;


            var MesActual = fechaActual.Month;    //.ToString("MMMM");
            var MesAnterior = fechaActual.Month - 1; //.ToString("MMMM");

            var NombreMesActual = fechaActual.ToString("MMMM").ToUpper();
            var NombreMesAnterior = fechaActual.AddMonths(- 1).ToString("MMMM").ToUpper();


            var Anterior = _SQLBDEntities.PAT_EXAMENES
                .Where(x => x.CREADO_EN.Month == MesAnterior
                    && x.CREADO_EN.Year==fechaActual.Year
                    )
                .Select(z=>new { z.PRECIO_PAGO,MES= NombreMesAnterior, z.CREADO_EN }).ToList();

            var ContadorAnterior = Anterior.Count();
            var VentaAnterior = Anterior.Select(x => x.PRECIO_PAGO).Sum();


            var Actual = _SQLBDEntities.PAT_EXAMENES
                .Where(x => x.CREADO_EN.Month == MesActual
                    && x.CREADO_EN.Year == fechaActual.Year
                    )
                .Select(z => new { z.PRECIO_PAGO, MES = NombreMesActual, z.CREADO_EN }).ToList();

            var ContadorActual = Actual.Count();
            var VentaActual = Actual.Select(x => x.PRECIO_PAGO).Sum();

            var listaActual = Actual.Select(x => new { x.MES, CONTADOR = ContadorActual, VENTA=VentaActual }).ToList();

            var listaAnterior = Anterior.Select(x => new { x.MES, CONTADOR = ContadorAnterior, VENTA=VentaAnterior }).ToList();

            var DashCompartivoMes = listaAnterior.Union(listaActual).ToList();

            
                
                //.VIEW_MES_MES_ANTERIOR.Select(x => new { x.MES, x.CANTIDAD, x.VENTA }).ToList();
            
            return Json(DashCompartivoMes, JsonRequestBehavior.AllowGet);
            
                        

        }

        [HttpGet]
        public JsonResult DashVenta()
        {

            DateTime fechaActual = DateTime.Now;

            var MesActual = fechaActual.Month;
            var AnioActual = fechaActual.Year;

            var Ventas = _SQLBDEntities.VIEW_COMPARATIVO_MES_ANIO
                .Where(x => x.anio == AnioActual)
                .Select(z => new { MES=z.mes, CONTADOR = z.Contador, VENTA = z.Valor }).ToList();
                      
            var DashCompartivoMes = Ventas;

            return Json(DashCompartivoMes, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult DashEstados()
        {

            DateTime fechaActual = DateTime.Now;
            
            var AnioActual = fechaActual.Year;

            var Estudios = _SQLBDEntities.VIEW_EXAMENES
                .Where(x => x.CREADO_EN.Year == AnioActual)
                .GroupBy(e => e.ESTADO_EXAMEN)
                .Select(g => new { ESTADO = g.Key, CANTIDAD = g.Select(e=>e.CODIGO).Distinct().Count() }).ToList();
                                        
            
            var DashEstados = Estudios.ToList();

            return Json(DashEstados, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult DashEstadoPagos()
        {

            DateTime fechaActual = DateTime.Now;

            var AnioActual = fechaActual.Year;

            var Estudios = _SQLBDEntities.VIEW_EXAMENES
                .Where(x => x.CREADO_EN.Year == AnioActual)
                .GroupBy(e => e.ESTADO_PAGO_CLIENTE)
                .Select(g => new { ESTADO = g.Key, CANTIDAD = g.Select(e => e.CODIGO).Distinct().Count() }).ToList();


            var DashEstadoPagos = Estudios.ToList();

            return Json(DashEstadoPagos, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult DashPacienteGenero()
        {

            var Pacientes = _SQLBDEntities.PAT_PACIENTES
                .GroupBy(e => e.SEXO)
                .Select(g => new { GENERO = g.Key, CANTIDAD = g.Select(e => e.ID).Distinct().Count() }).ToList();

            var DashPacienteGenero = Pacientes.ToList();

            return Json(DashPacienteGenero, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult DashPacienteEdad()
        {

            var PacientesR1 = _SQLBDEntities.PAT_PACIENTES
                .Where(x => x.EDAD >=0 && x.EDAD<=20)
                .GroupBy(e => e.EDAD >= 0 && e.EDAD <= 20)
                .Select(g => new { RANGO="MENOR DE 20", EDAD = g.Key, CANTIDAD = g.Select(e => e.ID).Distinct().Count() }).ToList();

            var PacientesR2 = _SQLBDEntities.PAT_PACIENTES
                .Where(x => x.EDAD >20 && x.EDAD <=40)
                .GroupBy(e => e.EDAD > 20 && e.EDAD <= 40)
                .Select(g => new { RANGO = "DE 20 A 40", EDAD = g.Key, CANTIDAD = g.Select(e => e.ID).Distinct().Count() }).ToList();

            var PacientesR3 = _SQLBDEntities.PAT_PACIENTES
                .Where(x => x.EDAD > 40 && x.EDAD <=60)
                .GroupBy(e => e.EDAD > 40 && e.EDAD <= 60)
                .Select(g => new { RANGO = "DE 40 A 60", EDAD = g.Key, CANTIDAD = g.Select(e => e.ID).Distinct().Count() }).ToList();

            var PacientesR4 = _SQLBDEntities.PAT_PACIENTES
                .Where(x => x.EDAD > 60)
                .GroupBy(e => e.EDAD > 60)
                .Select(g => new { RANGO = "MAYOR DE 60", EDAD = g.Key, CANTIDAD = g.Select(e => e.ID).Distinct().Count() }).ToList();

            var DashPacienteEdad = PacientesR1.Union(PacientesR2).Union(PacientesR3).Union(PacientesR4).ToList();

            return Json(DashPacienteEdad, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        public JsonResult DashTopClienteMes()
        {

            DateTime fechaActual = DateTime.Now;

            var MesActual = fechaActual.Month;    //.ToString("MMMM");
            var MesAnterior = fechaActual.Month - 1; //.ToString("MMMM");

            var NombreMesActual = fechaActual.ToString("MMMM").ToUpper();
            var NombreMesAnterior = fechaActual.AddMonths(-1).ToString("MMMM").ToUpper();


            var Anterior = _SQLBDEntities.VIEW_EXAMENES
                .Where(x => x.CREADO_EN.Month == MesAnterior
                    && x.CREADO_EN.Year == fechaActual.Year
                    )
                    .OrderByDescending(x=>x.CREADO_EN)
                .Select(z => new { z.CLIENTE,z.PRECIO_PAGO, MES = NombreMesAnterior, z.CREADO_EN }).Take(5).ToList();

            var ContadorAnterior = Anterior.Count();
            var VentaAnterior = Anterior.Select(x => x.PRECIO_PAGO).Sum();


            var Actual = _SQLBDEntities.VIEW_EXAMENES
                .Where(x => x.CREADO_EN.Month == MesActual
                    && x.CREADO_EN.Year == fechaActual.Year
                    )
                    .OrderByDescending(x => x.CREADO_EN)
                .Select(z => new { z.CLIENTE, z.PRECIO_PAGO, MES = NombreMesActual, z.CREADO_EN }).Take(5).ToList();

            var ContadorActual = Actual.Count();
            var VentaActual = Actual.Select(x => x.PRECIO_PAGO).Sum();

            var listaActual = Actual.Select(x => new { x.CLIENTE, x.MES, CONTADOR = ContadorActual, VENTA = VentaActual }).ToList();

            var listaAnterior = Anterior.Select(x => new { x.CLIENTE, x.MES, CONTADOR = ContadorAnterior, VENTA = VentaAnterior }).ToList();

            var DashTopClienteMes = listaAnterior.Union(listaActual).Take(5).ToList();


            return Json(DashTopClienteMes, JsonRequestBehavior.AllowGet);



        }
    }
}