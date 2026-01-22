using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Laboratorio;
using Blo.Seguridad;
using Blo.Administracion;
using Blo;
using Model;
using Ninject;

namespace Web.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmCambioPrecioController : BaseController
    {

     
        [Inject]
        public IExamenCambioPrecioBlo _cambioPrecioBlo { get; set; }

        [Inject]
        public IExamenesBlo _examenesBlo { get; set; }

        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }

        // GET: AdmCambioPrecio
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetSolicitudes(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _cambioPrecioBlo.GetSolicitudes(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveCambioPrecio(PAT_EXAMEN_CAMBIO_PRECIO data)
        {
            PAT_EXAMEN_CAMBIO_PRECIO Cambio = new PAT_EXAMEN_CAMBIO_PRECIO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _cambioPrecioBlo.ValidarSave(data.ID);
                using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                {

                    if (data.ID == 0)
                    {
                        Cambio.FECHA_SOLICITA = DateTime.Now;
                        Cambio.ID_USUARIO_SOLICITA = GetUserInfo().ID;
                        Cambio.ID_EXAMEN = data.ID_EXAMEN;
                        Cambio.PRECIO_SOLICITA = data.PRECIO_SOLICITA;
                        Cambio.RAZON = data.RAZON;
                        Cambio.ESTADO_SOLICITUD = 0; //0=SOLICITADO. 1=APROBADO. 2=RECHAZADO
                    }
                    if (data.ID != 0)
                    {
                        Cambio = _cambioPrecioBlo.GetById(data.ID);
                        Cambio.PRECIO_SOLICITA = data.PRECIO_SOLICITA;
                        Cambio.RAZON = data.RAZON;

                        if (data.ESTADO_SOLICITUD != 0)
                        {
                            Cambio.ESTADO_SOLICITUD = data.ESTADO_SOLICITUD;
                            Cambio.ID_USUARIO_AUTORIZA = GetUserInfo().ID;
                            Cambio.FECHA_AUTIROZA = DateTime.Now;
                            Cambio.PRECIO_AUTORIZA = data.PRECIO_AUTORIZA;
                            Cambio.OBSERVACION = data.OBSERVACION;
                        }

                    }

                    _cambioPrecioBlo.Save(Cambio);

                    //Cambiar Precio a Examen
                    PAT_EXAMENES examen = new PAT_EXAMENES();
                    examen = _examenesBlo.GetById(data.ID_EXAMEN);
                    examen.PRECIO_PAGO = data.PRECIO_AUTORIZA.Value;
                    examen.ACTUALIZADO_EN = DateTime.Now;
                    examen.ACTUALIZADO_POR = GetUserInfo().ID;
                    _examenesBlo.Save(examen);

                    //Guardar Estado examen
                    PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();
                    if (data.ESTADO_SOLICITUD == 1)
                    {
                        estado.ESTADO = "AUTORIZO CAMBIO DE PRECIO";
                    }
                    if (data.ESTADO_SOLICITUD == 2)
                    {
                        estado.ESTADO = "RECHAZO CAMBIO DE PRECIO";
                    }
                    estado.FECHA = DateTime.Now;
                    estado.ID_EXAMEN = examen.ID;
                    estado.ID_USUARIO = GetUserInfo().ID;
                    _examenesEstadoBlo.Save(estado);

                    scope.Complete();
                }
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