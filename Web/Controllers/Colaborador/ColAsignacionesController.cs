using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Administracion;
using Model;
using Ninject;
using Blo;
using Blo.Seguridad;
using System.Reflection;
using Web.Controllers;
using Blo.Laboratorio;
using Microsoft.Reporting.WebForms;


namespace Web.Controllers.Colaborador
{
    [NoCache]
    [Autorizacion]
    public class ColAsignacionesController : BaseController
    {

        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IExamenesBlo _examenesBlo { get; set; }
        [Inject]
        public IColaboradoresBlo _colaboradoresBlo { get; set; }
        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }
        [Inject]
        public ISolicitudBlo _solicitudBlo { get; set; }


        public ActionResult Index()
        {

            //ViewBag.colaborador =GetUserInfo().ID_COLABORADOR;

            ViewBag.colaborador = _colaboradoresBlo.GetById(GetUserInfo().ID_COLABORADOR).ID;
            ViewBag.nombreColaborador = "";
            var nomcol = _colaboradoresBlo.GetById(GetUserInfo().ID_COLABORADOR);
            if (nomcol.ID != 0)
            {
                ViewBag.nombreColaborador = _colaboradoresBlo.GetById(GetUserInfo().ID_COLABORADOR).DESCRIPCION.ToUpper();
            }
            return View();
        }

        //ASIGNACIONES EXAMENES
        [HttpGet]
        public JsonResult GetAsignacionesColaborador( int? page, int? limit, string sortBy, string direction,  string searchString = null)
        {
            try
            {
                int total;

                var col = GetUserInfo();
                var records = _examenesBlo.GetAsignacionesColaborador(out total, page, limit, sortBy, direction, col, searchString);
                

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }
        //ASIGNACIONES SOLICITUDES
        [HttpGet]
        public JsonResult GetAsignacionesColaboradorSolicitud(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total;

                var col = GetUserInfo();
                var records = _examenesBlo.GetMisAsignacionesSolicitudes(out total, page, limit, sortBy, direction, col, searchString);


                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }
        //GUARDAR ASIGNACION EXAMENES
        [HttpPost]
        public JsonResult SaveAsignacion(int[] ids)
        {
            PAT_EXAMENES examen = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

              
                    foreach (int exam in ids)
                    {
                        using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                        {
                            examen = _examenesBlo.GetById(exam);                            
                            examen.ESTADO_COLABORADOR = "ENTREGADO";
                            _examenesBlo.Save(examen);                  

                            scope.Complete();
                        }
                    }
       

            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        //GUARDAR ASIGNACION SOLICITUDES
        [HttpPost]
        public JsonResult SaveAsignacionSolicitudes(int[] ids)
        {
            PAT_SOLICITUD solicitud = new PAT_SOLICITUD();
            string mensaje = PropertiesBlo.msgExito;
            try
            {


                foreach (int sol in ids)
                {
                    using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                    {
                        solicitud =  _solicitudBlo.GetById(sol);
                        solicitud.ESTADO_COLABORADOR = "ENTREGADO";
                        solicitud.ESTADO = "COMPLETADO";
                        solicitud.ACTUALIZADO_EN= DateTime.Now;
                        solicitud.ACTUALIZADO_POR = GetUserInfo().ID;
                        _solicitudBlo.Save(solicitud);

                        scope.Complete();
                    }
                }


            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public void Reporte(long id)
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            Dictionary<string, string> parametersData = new Dictionary<string, string>();

            try
            {

                LoadReport("rptAsignacionColaborador",
                            "PDF",
                            true,
                            parameters,
                           _SQLBDEntities.VIEW_EXAMENES.AsNoTracking()
                           .Select(x => new
                           {
                               x.ID_EXAMEN,
                               x.CODIGO,
                               x.EXAMEN,
                               x.MUESTRA,
                               x.PACIENTE,
                               x.CLIENTE,
                               x.ID_COLABORADOR,
                               x.COLABORADOR
                           })
                           .Where(z => z.ID_COLABORADOR == id).ToList(),
                            "AsignacionesColaborador");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }
    }
}