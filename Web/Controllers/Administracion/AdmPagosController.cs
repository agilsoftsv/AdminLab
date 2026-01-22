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

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmPagosController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IPagosBlo _pagosBlo { get; set; }
        [Inject]
        public IOtrosIngresosBlo _ostrosIngresosBlo { get; set; }
        [Inject]
        public IEgresosBlo _egresosBlo { get; set; }
        [Inject]
        public IMetodoPagoBlo _metodoPagoBlo { get; set; }
        [Inject]
        public IClientesBlo _clientesBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; }
        [Inject]
        public IAseguradoraBlo _aseguradoraBlo { get; set; }
        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }


        public ActionResult Index()
        {
            ViewBag.otrosIngresos = _ostrosIngresosBlo.GetAll();
            ViewBag.egresos = _egresosBlo.GetAll();
            ViewBag.metodoPago = _metodoPagoBlo.GetAll();
            ViewBag.fecha = DateTime.Now.Date.ToString("dd/MM/yyyy");
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetPagosCliente(int? page, int? limit, string sortBy, string direction, string searchString = null)

        {
            try
            {
                int total;
                int start = (page.Value - 1) * limit.Value;
                var records = _pagosBlo.GetPagosCliente(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpGet]
        public JsonResult GetPagosAseguradora(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total;
                int start = (page.Value - 1) * limit.Value;
                var records = _pagosBlo.GetPagosAseguradora(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveCliente(int metodoPagoCliente, int[] ids, DateTime? fecha = null)
        {
            PAT_EXAMENES PagosCliente = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                if (metodoPagoCliente != 0)
                {
                    if (fecha != null)
                    {
                        foreach (int exam in ids)
                        {
                            using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                            {
                                PagosCliente = _pagosBlo.GetById(exam);
                                PagosCliente.ID_METODOPAGO = metodoPagoCliente;
                                PagosCliente.FECHA_PAGO_CLIENTE = fecha;
                                PagosCliente.APLICO_PAGO_CLIENTE = GetUserInfo().ID;
                                PagosCliente.ESTADO_PAGO = 1;
                                _pagosBlo.Save(PagosCliente);

                                PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();
                                estado.ESTADO = "PAGO CLIENTE";
                                estado.FECHA = fecha.Value;
                                estado.ID_EXAMEN = PagosCliente.ID;
                                estado.ID_USUARIO = GetUserInfo().ID;
                                _examenesEstadoBlo.Save(estado);

                                scope.Complete();
                            }
                        }

                    }
                    else
                        mensaje = "Seleccione una fecha";
                }
                else
                    mensaje = "Seleccione un metodo de pago";

            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAseguradora(int metodoPagoAseguradora, int[] ids, DateTime? fecha = null)
        {
            PAT_EXAMENES PagosAseguradora = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                if (metodoPagoAseguradora != 0)
                {
                    if (fecha != null)
                    {
                        foreach (int exam in ids)
                        {
                            using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                            {
                                PagosAseguradora = _pagosBlo.GetById(exam);
                                PagosAseguradora.ID_METODO_PAGO_ASEGURADORA = metodoPagoAseguradora;
                                PagosAseguradora.FECHA_PAGO_ASEGURADORA = fecha;
                                PagosAseguradora.APLICO_PAGO_ASEGURADORA = GetUserInfo().ID;
                                PagosAseguradora.ESTADO_PAGO_ASEGURADORA = 1;
                                _pagosBlo.Save(PagosAseguradora);

                                PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();
                                estado.ESTADO = "PAGO ASEGURADORA";
                                estado.FECHA = fecha.Value;
                                estado.ID_EXAMEN = PagosAseguradora.ID;
                                estado.ID_USUARIO = GetUserInfo().ID;
                                _examenesEstadoBlo.Save(estado);

                                scope.Complete();
                            }
                        }
                    }
                    else
                        mensaje = "Seleccione una fecha";
                }
                else
                    mensaje = "Seleccione un metodo de pago";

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
