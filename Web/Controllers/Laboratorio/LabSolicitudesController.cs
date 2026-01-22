using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Laboratorio;
using Blo.Administracion;
using Blo.Seguridad;
using Blo;
using Model;
using Ninject;
using System.Reflection;
using Web.Controllers;
using System.Text;
using System.Transactions;
using iTextSharp.text.pdf;
using System.Drawing;
using ZXing;
using System.Linq.Expressions;

namespace Web.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabSolicitudesController : BaseController
    {
        [Inject]
        public ISolicitudBlo _solicitudesBlo { get; set; }
        [Inject]
        public IHospitalesBlo _hospitalesBlo { get; set; }
        [Inject]
        public ITipoMuestraBlo _tipoMuestraBlo { get; set; }
        [Inject]
        public IPacientesBlo _pacienteBlo { get; set; }
        [Inject]
        public IClientesBlo _clientesBlo { get; set; }
        [Inject]
        public IColaboradoresBlo _colaboradoresBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarios { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; }
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }



        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.hospitales = _hospitalesBlo.GetAll();
            ViewBag.tipoMuestras = _tipoMuestraBlo.GetAll();
            ViewBag.clientes = _clientesBlo.GetAll();         
            //ViewBag.patologos = _rolUsuarios.GetPatologos();
            //ViewBag.ID_PACIENTE = id;
            //ViewBag.nombrePaciente = _pacienteBlo.GetById(id).NOMBRE.ToUpper();                 
            //ViewBag.pacientes = _pacienteBlo.GetAll();
            //ViewBag.colaboradores = _colaboradoresBlo.GetAll();
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();

            return View();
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
                if (GetUserInfo().IS_DOCTOR == true)
                {
                    var records = _solicitudesBlo.GetDatosGrid(out total, page, limit, sortBy, direction, true)
                        .Where(z => z.ESTADO != "COMPLETADO" && z.ID_CLIENTE==GetUserInfo().ID_DOCTOR)
                        .Select(x => new
                        {
                            x.ID,
                            x.SOLICITUD,
                            x.ID_HOSPITAL,
                            x.ID_TIPO_MUESTRA,
                            x.ID_CLIENTE,
                            CLIENTE = _SQLBDEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,                           
                            x.ESTADO,
                            x.ESTADO_COLABORADOR,
                            x.FECHA_MUESTRA,
                            x.CREADO_EN,
                            HOSPITAL = _SQLBDEntities.ADM_HOSPITALES.AsNoTracking().Where(h => h.ID == x.ID_HOSPITAL).FirstOrDefault().NOMBRE,
                            TIPO_MUESTRA = _SQLBDEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(t => t.ID == x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                            //x.ID_PACIENTE,
                            //PACIENTE = _SQLBDEntities.PAT_PACIENTES.AsNoTracking().Where(p => p.ID == x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                            x.DESCRIPCION
                            //,x.ID_COLABORADOR,                            
                            //COLABORADOR = (x.ID_COLABORADOR == 0 ? "SIN ASIGNAR" : _SQLBDEntities.ADM_COLABORADORES.AsNoTracking().Where(l => l.ID == x.ID_COLABORADOR).FirstOrDefault()?.DESCRIPCION),
                        });

                    return Json(new { records, total }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var records = _solicitudesBlo.GetDatosGrid(out total, page, limit, sortBy, direction, true)
                        .Where(z => z.ESTADO != "COMPLETADO")                        
                        .Select(x => new
                        {
                            x.ID,
                            x.SOLICITUD,
                            x.ID_HOSPITAL,
                            x.ID_TIPO_MUESTRA,
                            x.ID_CLIENTE,
                            CLIENTE = _SQLBDEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,                            
                            x.ESTADO,
                            x.ESTADO_COLABORADOR,
                            x.FECHA_MUESTRA,
                            x.CREADO_EN,
                            HOSPITAL = _SQLBDEntities.ADM_HOSPITALES.AsNoTracking().Where(h => h.ID == x.ID_HOSPITAL).FirstOrDefault().NOMBRE,
                            TIPO_MUESTRA = _SQLBDEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(t => t.ID == x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                           // x.ID_PACIENTE,
                            //PACIENTE = _SQLBDEntities.PAT_PACIENTES.AsNoTracking().Where(p => p.ID == x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                            x.DESCRIPCION,
                            x.ID_COLABORADOR,
                            COLABORADOR = (x.ID_COLABORADOR == 0 ? "SIN ASIGNAR" : _SQLBDEntities.ADM_COLABORADORES.AsNoTracking().Where(l => l.ID == x.ID_COLABORADOR).FirstOrDefault()?.DESCRIPCION)
                        });
                    return Json(new { records, total }, JsonRequestBehavior.AllowGet);
                }
                
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        public static byte[] ImageToByte(Image img) { ImageConverter converter = new ImageConverter(); return (byte[])converter.ConvertTo(img, typeof(byte[])); }


        [HttpPost]
        public JsonResult Save(PAT_SOLICITUD data)
        {
            PAT_SOLICITUD Solicitudes = new PAT_SOLICITUD();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _solicitudesBlo.ValidarSave(data.ID);

                using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                {

                    if (data.ID != 0)
                    {
                        Solicitudes = _solicitudesBlo.GetById(data.ID);
                        Solicitudes.ACTUALIZADO_EN = DateTime.Now;
                        Solicitudes.ACTUALIZADO_POR = GetUserInfo().ID;
                        if (data.ESTADO!=null)
                        {
                            Solicitudes.ESTADO = data.ESTADO;
                        }
                        else
                        {
                            Solicitudes.ESTADO= "CREADO";
                        }
                       
                        
                    }
                    else
                    {
                        Solicitudes.CREADO_EN = DateTime.Now;
                        Solicitudes.CREADO_POR = GetUserInfo().ID;                        
                        Solicitudes.ESTADO= "CREADO";
                        //GENRAR CODIGO DE REFERENCIA ALEATOREO
                        var characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                        var Charsarr = new char[8];
                        var random = new Random();

                        for (int i = 0; i < Charsarr.Length; i++)
                        {
                            Charsarr[i] = characters[random.Next(characters.Length)];
                        }

                        var resultString = new String(Charsarr);

                        Solicitudes.SOLICITUD = data.ID_CLIENTE+"-"+resultString+"-"+data.ID_TIPO_MUESTRA;
                    }

                    Solicitudes.ID_CLIENTE = data.ID_CLIENTE;
                    Solicitudes.FECHA_MUESTRA = data.FECHA_MUESTRA;
                    Solicitudes.ESTADO_COLABORADOR = "PENDIENTE";

                    var Hospital_Default = _hospitalesBlo.GetAll().FirstOrDefault(h => h.CODIGO.Contains("GEN-HOSPITAL"));

                    if (Hospital_Default == null)
                        throw new Exception("Hospital genérico 'GEN-HOSPITAL' no está registrado.");

                    Solicitudes.ID_HOSPITAL = (data.ID_HOSPITAL == null || data.ID_HOSPITAL == 0)
                        ? Hospital_Default.ID
                        : data.ID_HOSPITAL;


                    var Paciente_Default = _pacienteBlo.GetAll().FirstOrDefault(h => h.NOMBRE.Contains("SIN-PACIENTE-ASIGNADO"));

                    if (Paciente_Default == null)
                        throw new Exception("Paciente genérico 'SIN-PACIENTE-ASIGNADO' no está registrado.");

                    Solicitudes.ID_PACIENTE = (data.ID_PACIENTE == null || data.ID_PACIENTE == 0)
                        ? Paciente_Default.ID
                        : data.ID_PACIENTE;

                  //  int Paciente_Default = _pacienteBlo.GetAll().Where(p=>p.NOMBRE== "SIN-PACIENTE-ASIGNADO").Select(z=>z.ID).First();

                    //if (data.ID_HOSPITAL == null || data.ID_HOSPITAL == 0)
                    //{
                    //    Solicitudes.ID_HOSPITAL =  Hospital_Default;
                    //}
                    //else
                    //{
                    //    Solicitudes.ID_HOSPITAL = data.ID_HOSPITAL;
                    //}

                    //if (data.ID_PACIENTE == null || data.ID_PACIENTE == 0)
                    //{
                    //    Solicitudes.ID_PACIENTE = Paciente_Default;
                    //}
                    //else
                    //{
                    //    Solicitudes.ID_PACIENTE = data.ID_PACIENTE;
                    //}

                    if (GetUserInfo().IS_DOCTOR == true)
                    {
                        Solicitudes.ID_CLIENTE = GetUserInfo().ID_DOCTOR;
                    }
                    else
                    {
                        Solicitudes.ID_CLIENTE = data.ID_CLIENTE;
                    }
                    Solicitudes.DESCRIPCION = data.DESCRIPCION;
                    if(data.ID_COLABORADOR==null)
                    {
                        Solicitudes.ID_COLABORADOR = 0;
                    }
                    else
                    {
                        Solicitudes.ID_COLABORADOR = data.ID_COLABORADOR;
                        Solicitudes.ID_ASIGNO = GetUserInfo().ID;
                        Solicitudes.FECHA_ASIGNACION = DateTime.Now;
                    }
                    

                    Solicitudes.ID_TIPO_MUESTRA = data.ID_TIPO_MUESTRA;


                    if (data.ID == 0)
                    {                        
                        //Generar codigo QR
                        BarcodeWriter br = new BarcodeWriter();
                        br.Format = BarcodeFormat.QR_CODE;
                        Bitmap bm = new Bitmap(br.Write(Solicitudes.SOLICITUD), 300, 300);
                        Solicitudes.CODIGO_BARRA = ImageToByte(bm);

                        //AL CREAR DEBE ESTAR SIN ASIGNAR.
                        Solicitudes.ESTADO = "CREADO";
                        Solicitudes.ESTADO_COLABORADOR = "PENDIENTE";

                    }
                    _solicitudesBlo.Save(Solicitudes);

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

        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _solicitudesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                //Expression<Func<PAT_EXAMEN_ESTADOS, bool>> condicion = p => p.ID_EXAMEN == id;

                //foreach (var item in _examenesEstadoBlo.GetAllSearch(condicion))
                //{
                //    _examenesEstadoBlo.Remove(item.ID);
                //}
                _solicitudesBlo.Remove(id);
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