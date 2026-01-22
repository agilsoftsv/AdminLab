using Blo.Laboratorio;
using Microsoft.Reporting.WebForms;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web.Controllers.Reportes
{
    public class RptResultadoExamenController : BaseController
    {

        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public void Reporte(string fechaInicial, string fechaFinal, string formato)
        {
            DateTime fechaIni = DateTime.Parse(fechaInicial);
            DateTime fechaFin = DateTime.Parse(fechaFinal).AddHours(23);
            List<ReportParameter> parameters = new List<ReportParameter>();
            Dictionary<string, string> parametersData = new Dictionary<string, string>();

            try
            {
                //Crear parametros para la generación de la matriz
                parametersData.Add("FechaInicial", fechaIni.ToString());
                parametersData.Add("FechaFinal", fechaFinal.ToString());

                foreach (var param in parametersData)
                {
                    ReportParameter parameter = new ReportParameter();
                    parameter.Name = param.Key;
                    parameter.Values.Add(param.Value);
                    parameters.Add(parameter);
                }

                LoadReport("rptResultadoExamen",
                            formato,
                            true,
                            parameters,
                           _SQLBDEntities.VIEW_RESULTADO_EXAMEN,
                            "ResultadoExamen");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }
    }
}