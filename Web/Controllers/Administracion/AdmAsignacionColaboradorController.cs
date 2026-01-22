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

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmAsignacionColaboradorController : BaseController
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
        public ISolicitudBlo _solicitudesBlo { get; set; }

        public ActionResult Index()
        {
            ViewBag.colaboradores = _colaboradoresBlo.GetAll();
            return View();
        }



        [HttpGet]
        public JsonResult GetExamenesColaboradores(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total;
                var records = _examenesBlo.GetExamenesColaboradores(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveColaborador(int idColaborador, int[] ids)
        {
            PAT_EXAMENES examen = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                if (idColaborador != 0)
                {

                    foreach (int exam in ids)
                    {
                        using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                        {
                            examen = _examenesBlo.GetById(exam);
                            examen.ID_COLABORADOR = idColaborador;
                            examen.ESTADO_COLABORADOR = "EN RUTA";
                            examen.ID_ASIGNO= GetUserInfo().ID;
                            examen.FECHA_ASIGNACION = DateTime.Now;
                            _examenesBlo.Save(examen);

                            PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();
                            estado.ESTADO = "EN RUTA";
                            estado.FECHA = DateTime.Now;
                            estado.ID_EXAMEN = examen.ID;
                            estado.ID_USUARIO = GetUserInfo().ID;
                            _examenesEstadoBlo.Save(estado);

                            scope.Complete();
                        }
                    }
                }
                else
                    mensaje = "Seleccione un colaborador";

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
                           .Select(x=>new
                           {
                               x.ID_EXAMEN,x.CODIGO,x.EXAMEN,x.MUESTRA,x.PACIENTE,x.CLIENTE,x.ID_COLABORADOR,x.COLABORADOR,x.ESTADO_COLABORADOR
                           })
                           .Where(z => z.ID_COLABORADOR == id && z.ESTADO_COLABORADOR == "EN RUTA").ToList(),
                            "AsignacionesColaborador");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }

        [HttpGet]
        public JsonResult GetMisExamenesAsignados(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total;
                var asigno = GetUserInfo();
                var records = _examenesBlo.GetMisAsignaciones(out total, page, limit, sortBy, direction,asigno, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveReasignarColaborador(int idColaborador2, int[] ids2)
        {
            PAT_EXAMENES examen2 = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                if (idColaborador2 != 0)
                {

                    foreach (int exam2 in ids2)
                    {
                        using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                        {
                            examen2 = _examenesBlo.GetById(exam2);
                            examen2.ID_COLABORADOR = idColaborador2;
                            examen2.ESTADO_COLABORADOR = "EN RUTA";
                            examen2.ID_ASIGNO = GetUserInfo().ID;
                            examen2.FECHA_ASIGNACION = DateTime.Now;
                            _examenesBlo.Save(examen2);

                            PAT_EXAMEN_ESTADOS estado2 = new PAT_EXAMEN_ESTADOS();
                            estado2.ESTADO = "EN RUTA";
                            estado2.FECHA = DateTime.Now;
                            estado2.ID_EXAMEN = examen2.ID;
                            estado2.ID_USUARIO = GetUserInfo().ID;
                            _examenesEstadoBlo.Save(estado2);

                            scope.Complete();
                        }
                    }
                }
                else
                    mensaje = "Seleccione un colaborador";

            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSolicitudes(int? page, int? limit, string sortBy, string direction, string searchString = null)                                         
        {
            try
            {
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "CREADO_EN" : sortBy;
                direction = direction == null ? "desc" : direction;
                var total = 0;

                var records = _solicitudesBlo.GetDatosGrid(out total, page, limit, sortBy, direction, true)
                      .Where(z => z.ESTADO == "CREADO")
                  .Select(x => new
                    {
                        x.ID,
                        x.SOLICITUD,
                        x.ID_HOSPITAL,
                        x.ID_TIPO_MUESTRA,
                        x.ID_CLIENTE,
                        CLIENTE = _SQLBDEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,
                        x.ID_COLABORADOR,
                        COLABORADOR = (x.ID_COLABORADOR ==0 ? "SIN ASIGNAR" : _SQLBDEntities.ADM_COLABORADORES.AsNoTracking().Where(l => l.ID == x.ID_COLABORADOR).FirstOrDefault()?.DESCRIPCION),                        
                        x.ESTADO,
                        x.FECHA_MUESTRA,
                        x.CREADO_EN,
                        HOSPITAL = _SQLBDEntities.ADM_HOSPITALES.AsNoTracking().Where(h => h.ID == x.ID_HOSPITAL).FirstOrDefault().NOMBRE,
                        TIPO_MUESTRA = _SQLBDEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(t => t.ID == x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                        x.ID_PACIENTE,
                        PACIENTE = _SQLBDEntities.PAT_PACIENTES.AsNoTracking().Where(p => p.ID == x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                        x.DESCRIPCION
                        
                    });


                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveSolicitudColaborador(int idColaborador3, int[] ids3)
        {
            PAT_SOLICITUD solicitud = new PAT_SOLICITUD();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                if (idColaborador3 != 0)
                {

                    foreach (int sol in ids3)
                    {
                        using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                        {
                            solicitud = _solicitudesBlo.GetById(sol);
                            solicitud.ID_COLABORADOR = idColaborador3;
                            solicitud.ESTADO = "ASIGNADO";
                            solicitud.ESTADO_COLABORADOR = "ASIGNADO";
                            solicitud.ID_ASIGNO = GetUserInfo().ID;
                            solicitud.FECHA_ASIGNACION = DateTime.Now;
                            _solicitudesBlo.Save(solicitud);
                            
                            scope.Complete();
                        }
                    }
                }
                else
                    mensaje = "Seleccione un colaborador";

            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public void ReporteSolicitud(long id)
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            Dictionary<string, string> parametersData = new Dictionary<string, string>();

            try
            {

                LoadReport("rptAsignacionColaboradorSolicitud",
                            "PDF",
                            true,
                            parameters,
                           _SQLBDEntities.PAT_SOLICITUD.AsNoTracking()
                           .Where(z => z.ID_COLABORADOR == id && z.ESTADO_COLABORADOR == "ASIGNADO")
                           .Select(x => new
                           {
                               x.ID,
                               x.SOLICITUD,
                               MUESTRA=_SQLBDEntities.PAT_TIPO_MUESTRA.Where(M=>M.ID==x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                               PACIENTE=_SQLBDEntities.PAT_PACIENTES.Where(P=>P.ID==x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                               CLIENTE=_SQLBDEntities.ADM_CLIENTES.Where(L=>L.ID==x.ID_CLIENTE).FirstOrDefault().NOMBRE,
                               COLABORADOR=_SQLBDEntities.ADM_COLABORADORES.Where(C=>C.ID==x.ID_COLABORADOR).FirstOrDefault().DESCRIPCION,
                               x.DESCRIPCION,
                               x.ESTADO_COLABORADOR,
                               x.ID_COLABORADOR
                           })
                           .ToList(),
                            "AsignacionColaboradorSolicitud");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }

        [HttpGet]
        public JsonResult GetMisSolicitudesAsignados(int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {
                int total;
                var asigno = GetUserInfo();
                var records = _solicitudesBlo.GetMisAsignaciones(out total, page, limit, sortBy, direction, asigno, searchString);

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
