using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Administracion;
using Model;
using Ninject;
using Blo;
using System.Reflection;
using Web.Controllers;
using ZXing;
using System.Drawing;
using Microsoft.Reporting.WebForms;
using Model.Administracion;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmClientesController : BaseController
    {
        
        private readonly IClientesBlo _clientesBlo;

        public AdmClientesController(IClientesBlo clienteBlo)
        {
            _clientesBlo = clienteBlo;
        }

        public ActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public JsonResult GetClientes(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _clientesBlo.GetClientes(out total, page, limit, sortBy, direction, searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(ADM_CLIENTES data)
        {
            ADM_CLIENTES Clientes = new ADM_CLIENTES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _clientesBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                {
                    Clientes = _clientesBlo.GetById(data.ID);
                    Clientes.ACTUALIZADO_EN = DateTime.Now;
                    Clientes.ACTUALIZADO_POR = GetUserInfo().ID;
                }
                else
                {
                    Clientes.CREADO_EN = DateTime.Now;
                    Clientes.CREADO_POR = GetUserInfo().ID;
                }
                Clientes.NOMBRE = data.NOMBRE;
                Clientes.TELEFONO = data.TELEFONO;
                Clientes.DIRECCION = data.DIRECCION;
                Clientes.CORREO = data.CORREO;
                Clientes.FECHA_NACIMIENTO = data.FECHA_NACIMIENTO;
                              
                _clientesBlo.Save(Clientes);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _clientesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _clientesBlo.Remove(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        /////////////////////////////////////////////////////////
        //Generar QR Estado de Cuenta         
        public List<AdmQREstadoCuenta> QREstado_Cuenta(DateTime FechaFin, int cliente)
        {
            string mensaje = PropertiesBlo.msgExito;
            string ListaID = "";


            try
            {
                           
                var IdsEstadoCuenta = _clientesBlo.QREstado_Cuenta(FechaFin, cliente).ToList();
                if (!IdsEstadoCuenta.Any())
                    ListaID = "0";
                foreach (var item in IdsEstadoCuenta)
                {
                    ListaID = ListaID + item + "|";
                }

                BarcodeWriter br = new BarcodeWriter();
                br.Format = BarcodeFormat.QR_CODE;
                Bitmap bm = new Bitmap(br.Write(ListaID), 300, 300);

                List<AdmQREstadoCuenta> lista = new List<AdmQREstadoCuenta>();
                AdmQREstadoCuenta imagen = new AdmQREstadoCuenta();

                imagen.QR = ImageToByte(bm);

                lista.Add(imagen);


                return lista;
            }
            catch (Exception ex)
            {
                
                log.Error(ex);
                mensaje = ex.Message;

                return null;
            }
          
            
        }
        public static byte[] ImageToByte(Image img) { ImageConverter converter = new ImageConverter(); return (byte[])converter.ConvertTo(img, typeof(byte[])); }

        [HttpGet]
        public void Reporte(int id)
        {
            List<ReportParameter> parameters = new List<ReportParameter>();
            Dictionary<string, string> parametersData = new Dictionary<string, string>();

            List<AdmQREstadoCuenta> lista = new List<AdmQREstadoCuenta>();

            try
            {
                
                var FechaFin= DateTime.Now;
                var dia = FechaFin.Day;
                var mes = FechaFin.Month;
                var anio = FechaFin.Year;
                var Date = FechaFin.Date.ToString("dd-MM-yyyy");
                var fecha = dia + "-" + mes + "-" + anio;               
                var ExamenesEstadoCuenta = _SQLBDEntities.FN_ESTADO_CUENTA(DateTime.Parse(fecha), id).ToList();

                 lista = QREstado_Cuenta(DateTime.Parse(fecha), id);                

                LoadReport("rptEstadoCuenta",
                            "PDF",
                            true,
                            parameters,
                            ExamenesEstadoCuenta,
                            "EstadoCuenta",
                            lista,
                            "QREstado"
                            );
                 
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new HttpException(404, null);
            }
        }


    }
}
