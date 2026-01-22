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

namespace View.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabExamenesController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IExamenesBlo _examenesBlo { get; set; }
        [Inject]
        public IHospitalesBlo _hospitalesBlo { get; set; }
        [Inject]
        public ITipoMuestraBlo _tipoMuestraBlo { get; set; }
        [Inject]
        public IPacientesBlo _pacienteBlo { get; set; }
        [Inject]
        public IClientesBlo _clientesBlo { get; set; }
        [Inject]
        public IAseguradoraBlo _aseguradoraBlo { get; set; }
        [Inject]
        public IColaboradoresBlo _colaboradoresBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarios { get; set; }
        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }
        [Inject]
        public IMetodoPagoBlo _metodoPagoBlo { get; set; }
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }
        [Inject]
        public ITipoExamenPrecioBlo _tipoExamenPrecioBlo { get; set; }
        [Inject]
        public IPaisesBlo _paisesBlo { get; set; }
        [Inject]
        public IDepartamentosBlo _departamentoBlo { get; set; }
        [Inject]
        public IMunicipiosBlo _municipiosBlo { get; set; }
        [Inject]
        public ICampaniasBlo _campaniasBlo { get; set; }
        [Inject]
        public ISucursalBlo _sucursalBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; }
        [Inject]
        public ISolicitudBlo _solicitudBlo { get; set; }


        [HttpGet]
        public ActionResult Index(int id,long idSol=0)
        {
            ViewBag.hospitales = _hospitalesBlo.GetAll();
            ViewBag.tipoMuestras = _tipoMuestraBlo.GetAll();
            ViewBag.clientes = _clientesBlo.GetAll();
            ViewBag.aseguradoras = _aseguradoraBlo.GetAll();
            ViewBag.patologos = _rolUsuarios.GetPatologos();
            ViewBag.ID_PACIENTE = id;
            ViewBag.nombrePaciente = _pacienteBlo.GetById(id).NOMBRE.ToUpper();
            ViewBag.metodosPagos = _metodoPagoBlo.GetAll();
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();

            ViewBag.pais = _paisesBlo.GetAll();
            ViewBag.departamento = _departamentoBlo.GetAll();
            ViewBag.municipio = _municipiosBlo.GetAll();
            ViewBag.sucursales = _sucursalBlo.GetAll();
            ViewBag.pacientes = _pacienteBlo.GetAll();

            PAT_SOLICITUD sol  = null;
            if (idSol > 0)
            {
                sol= _solicitudBlo.GetById(idSol);
            }
            ViewBag.Solicitud = sol;
            ViewBag.cargarModal = sol != null ? "S" : "N";
            log.Info(ViewBag.nombrePaciente);
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetExamenes(int? page, int? limit, string sortBy, int idPaciente, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _examenesBlo.GetDatosDetalle(out total, page, limit, sortBy, direction, "ID_PACIENTE", idPaciente, true).
                    Select(x => new
                    {
                        x.ID,
                        x.CODIGO,
                        x.ID_HOSPITAL,
                        x.ID_TIPO_MUESTRA,
                        x.ID_CLIENTE,
                        x.DIAGNOSTICO_CLINICO,
                        x.HISTORIA_CLINICA,
                        x.TRATAMIENTO,
                        x.BIOPSIAS_PREVIAS,
                        x.ESTADO_PAGO,
                        x.ID_ASEGURADORA,
                        x.ESTADO,
                        x.ID_PATOLOGO,
                        HOSPITAL = x.ADM_HOSPITALES.NOMBRE,
                        TIPO_MUESTRA = x.PAT_TIPO_MUESTRA.NOMBRE,
                        CLIENTE = x.PAT_PACIENTES.NOMBRE,
                        x.DESCRIPCION,
                        x.ID_METODOPAGO,
                        x.PRECIO_PAGO,
                        x.PRECIO_BASE,
                        x.PAGO_CLIENTE,
                        x.PAGO_ASEGURADORA,
                        x.FECHA_PAGO_ASEGURADORA,
                        x.FECHA_PAGO_CLIENTE,
                        x.PORCENTAJE_ASEGURADORA,
                        x.ID_SUCURSAL,
                        x.ID_CAMPANIA,
                        x.ES_POSITIVO,
                        x.EXPEDIENTE,
                        PATOLOGO = _SQLBDEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE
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
        public JsonResult Save(PAT_EXAMENES data)
        {
            PAT_EXAMENES Examenes = new PAT_EXAMENES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _examenesBlo.ValidarSave(data.ID);

                using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                {

                    if (data.ID != 0)
                    {
                        Examenes = _examenesBlo.GetById(data.ID);
                        Examenes.ACTUALIZADO_EN = DateTime.Now;
                        Examenes.ACTUALIZADO_POR = GetUserInfo().ID;
                        Examenes.ESTADO = data.ESTADO;
                        Examenes.ES_POSITIVO = data.ES_POSITIVO;
                    }
                    else
                    {
                        Examenes.CREADO_EN = DateTime.Now;
                        Examenes.CREADO_POR = GetUserInfo().ID;
                        Examenes.FECHA_RECIBIDA = DateTime.Now;
                        Examenes.ESTADO = PAT_EXAMENES.ESTADO_NUEVO;
                        Examenes.REFERENCIA = data.REFERENCIA;
                        Examenes.ES_POSITIVO = false;

                        if(!string.IsNullOrEmpty(Examenes.REFERENCIA) )
                        {
                            Expression<Func<PAT_EXAMENES, bool>> condicion = p => p.REFERENCIA == Examenes.REFERENCIA;
                            if (_examenesBlo.GetAllSearch(condicion).Any())
                            {
                                throw new Exception("Ya existe un examen con esta referencia");
                            }
                            else
                            {
                                Expression<Func<PAT_SOLICITUD, bool>> condicionSol = p => p.SOLICITUD == Examenes.REFERENCIA;
                                var solicitud = _solicitudBlo.GetAllSearch(condicionSol).FirstOrDefault();
                                solicitud.ESTADO = "COMPLETADO";
                                solicitud.ESTADO_COLABORADOR = "COMPLETADO";
                                _solicitudBlo.Save(solicitud);
                            }
                            
                        }

                    }

                    Examenes.ID_HOSPITAL = data.ID_HOSPITAL;

                    Examenes.ID_PACIENTE = data.ID_PACIENTE;
                    Examenes.ID_CLIENTE = data.ID_CLIENTE;
                    Examenes.DIAGNOSTICO_CLINICO = data.DIAGNOSTICO_CLINICO;
                    Examenes.HISTORIA_CLINICA = data.HISTORIA_CLINICA;
                    Examenes.TRATAMIENTO = data.TRATAMIENTO;
                    Examenes.BIOPSIAS_PREVIAS = data.BIOPSIAS_PREVIAS;
                    Examenes.ID_ASEGURADORA = data.ID_ASEGURADORA;
                    Examenes.ID_SUCURSAL = data.ID_SUCURSAL;
                    Examenes.EXPEDIENTE = data.EXPEDIENTE;
            
                    var valor = _tipoMuestraBlo.GetById(data.ID_TIPO_MUESTRA, true);

                    if (data.ID_CAMPANIA == null) // Esto es si no viene de una campaña se toma el precio definido para el tipo de examen
                    {

                        if (Examenes.ID_TIPO_MUESTRA != data.ID_TIPO_MUESTRA || data.ID == 0)
                        {                                                                
                                        Examenes.PRECIO_BASE = valor.PRECIO;                                                                    
                        }

                    }
                    else // Esto sera si viene de una campaña
                    {
                        Examenes.ID_CAMPANIA = data.ID_CAMPANIA;

                        if (Examenes.ID_CAMPANIA != data.ID_CAMPANIA || data.ID == 0)
                        {
                            if (valor.PAT_TIPO_EXAMEN.ADM_CAMPANIAS != null)
                            {
                                if (valor.PAT_TIPO_EXAMEN.ADM_CAMPANIAS.Any())
                                {
                                    var pprecio = valor.PAT_TIPO_EXAMEN.ADM_CAMPANIAS.Where(p => p.ID == data.ID_CAMPANIA).FirstOrDefault();
                                    if (pprecio != null)
                                    {
                                        Examenes.PRECIO_BASE = pprecio.PRECIO_UNITARIO;
                                    }
                                    else
                                    {
                                        Examenes.PRECIO_BASE = data.PRECIO_PAGO;
                                    }
                                }
                                else
                                {
                                    Examenes.PRECIO_BASE = data.PRECIO_PAGO;
                                }
                            }
                            else
                            {
                                Examenes.PRECIO_BASE = data.PRECIO_PAGO;
                            }
                        }

                    }


                    Examenes.ID_TIPO_MUESTRA = data.ID_TIPO_MUESTRA;
                    //Examenes.ESTADO = PAT_EXAMENES.ESTADO_NUEVO;
                    Examenes.ID_PATOLOGO = data.ID_PATOLOGO;
                    Examenes.DESCRIPCION = data.DESCRIPCION;
                    Examenes.ID_METODOPAGO = data.ID_METODOPAGO;
                    Examenes.PRECIO_PAGO = data.PRECIO_PAGO;

                    if (data.ESTADO_PAGO != PAT_EXAMENES.PAGO_PENDIENTE)
                    {
                        Examenes.FECHA_PAGO_CLIENTE = DateTime.Now;
                    }

                    Examenes.PAGO_CLIENTE = data.PAGO_CLIENTE;
                    Examenes.PAGO_ASEGURADORA = data.PAGO_ASEGURADORA;
                    Examenes.PORCENTAJE_ASEGURADORA = data.PORCENTAJE_ASEGURADORA;

                    if (data.PORCENTAJE_ASEGURADORA == 100)
                    {
                        Examenes.FECHA_PAGO_CLIENTE = DateTime.Now;
                        Examenes.ESTADO_PAGO = PAT_EXAMENES.PAGO_TOTAL;
                        Examenes.APLICO_PAGO_CLIENTE = GetUserInfo().ID;

                    }
                    else
                    {
                        Examenes.ESTADO_PAGO = data.ESTADO_PAGO;
                    }



                    //_examenesBlo.Save(Examenes);

                    //GENERAR CODIGO
                    //UcBKmq2XE5a1 --- 0.001% de duplicados en 100 millones.
                    //StringBuilder generaCodigo = new StringBuilder();
                    //Enumerable.Range(65, 26).Select(e => ((char)e).ToString()).Concat(Enumerable.Range(97, 26).Select(e => ((char)e).ToString())).Concat(Enumerable.Range(0, 10).Select(e => e.ToString())).OrderBy(e => Guid.NewGuid()).Take(12).ToList().ForEach(e => generaCodigo.Append(e));
                    //Examenes.CODIGO = generaCodigo.ToString();

                    //GENERAR CODIGO DE BARRA
                    //context.Response.ContentType = "image/gif";
                    //if (Examenes.CODIGO.Length > 0)
                    //{

                    //    Barcode128 code128 = new Barcode128();
                    //    code128.CodeType = Barcode.CODE128;
                    //    code128.ChecksumText = true;
                    //    code128.GenerateChecksum = true;
                    //    code128.Code = Examenes.CODIGO;
                    //    System.Drawing.Bitmap bm = new System.Drawing.Bitmap(code128.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White));
                    //    //bm.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif);

                    //    Examenes.CODIGO_BARRA = ImageToByte(bm);
                    //}

                    if (data.ID == 0)
                    {
                        //Generar codigo 20210106-1
                        PAT_TIPO_MUESTRA tipoMuestra = _tipoMuestraBlo.GetById(data.ID_TIPO_MUESTRA);
                        PAT_TIPO_EXAMEN tipoExamen = _tipoExamenBlo.GetById(tipoMuestra.ID_TIPO_EXAMEN);
                        Examenes.CODIGO = tipoExamen.CODIGO.Trim() + tipoExamen.CORRELATIVO;

                        //Generar codigo QR
                        BarcodeWriter br = new BarcodeWriter();
                        br.Format = BarcodeFormat.QR_CODE;
                        Bitmap bm = new Bitmap(br.Write(Examenes.CODIGO), 300, 300);
                        Examenes.CODIGO_BARRA = ImageToByte(bm);

                        //aunmentar correlativo
                        tipoExamen.CORRELATIVO++;
                        _tipoExamenBlo.Save(tipoExamen);

                    }
                    _examenesBlo.Save(Examenes);

                    if(data.ID == 0)
                    {
                        PAT_EXAMEN_ESTADOS estados = new PAT_EXAMEN_ESTADOS();
                        estados.ESTADO = Examenes.ESTADO;
                        estados.FECHA = DateTime.Now;
                        estados.ID_EXAMEN = Examenes.ID;
                        estados.ID_USUARIO = GetUserInfo().ID;
                        _examenesEstadoBlo.Save(estados);
                    }

                    if (Examenes.ESTADO_PAGO == PAT_EXAMENES.PAGO_TOTAL)
                    {
                        PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();
                        estado.ESTADO = "PAGO CLIENTE";
                        estado.FECHA = DateTime.Now;
                        estado.ID_EXAMEN = Examenes.ID;
                        estado.ID_USUARIO = GetUserInfo().ID;
                        _examenesEstadoBlo.Save(estado);
                    }

                   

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

        public static byte[] ImageToByte(Image img) { ImageConverter converter = new ImageConverter(); return (byte[])converter.ConvertTo(img, typeof(byte[])); }


        [HttpPost]
        public JsonResult SaveTipoMuestra(PAT_TIPO_MUESTRA data)
        {
            PAT_TIPO_MUESTRA TipoMuestra = new PAT_TIPO_MUESTRA();
            List<PAT_TIPO_MUESTRA> TiposMuestras = new List<PAT_TIPO_MUESTRA>();
            int id = 0;
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _tipoMuestraBlo.ValidarSave(data.ID);

                TipoMuestra.NOMBRE = data.NOMBRE;
                TipoMuestra.ID_TIPO_EXAMEN = data.ID_TIPO_EXAMEN;

                _tipoMuestraBlo.Save(TipoMuestra);
                id = TipoMuestra.ID;
                TiposMuestras = _tipoMuestraBlo.GetAll();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje, id, TiposMuestras }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SaveReasignacion(int ID_PACIENTE_REA, long ID_EXAMEN_REA)
        {

            string mensaje = PropertiesBlo.msgExito;
            try
            {
                if(ID_PACIENTE_REA >0 && ID_EXAMEN_REA > 0)
                {
                    var examen = _examenesBlo.GetById(ID_EXAMEN_REA);
                    examen.ID_PACIENTE = ID_PACIENTE_REA;
                    _examenesBlo.Save(examen);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetCampaniasxTipoMuestra(int id)
        {
            PAT_TIPO_MUESTRA TipoMuestra = new PAT_TIPO_MUESTRA();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                var tipoExamen = _tipoMuestraBlo.GetById(id);
                Expression<Func<ADM_CAMPANIAS, bool>> condicion = p => p.ID_TIPO_EXAMEN == tipoExamen.ID_TIPO_EXAMEN && p.ESTADO && (p.CANTIDAD_TOTAL - p.PAT_EXAMENES.Count()) > 0;

                var lista = _campaniasBlo.GetAllSearch(condicion, true)
                     .Select(x => new { x.ID, x.NOMBRE }).ToList(); ;

                return Json(new { lista }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
                List<ADM_CAMPANIAS> lista = new List<ADM_CAMPANIAS>();
                return Json(new { lista }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public JsonResult PrecioExamen(int muestra)
        {
            try
            {
                PAT_TIPO_MUESTRA tipoMuestra = _tipoMuestraBlo.GetById(muestra);
                
                decimal valor = tipoMuestra.PRECIO;                

                return Json(new { valor }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }

        [HttpPost]
        public JsonResult PrecioExamenCampania(long idCampania)
        {
            decimal valor = 0;
            try
            {
                ADM_CAMPANIAS campania = _campaniasBlo.GetById(idCampania);
                valor = campania.PRECIO_UNITARIO;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }

            return Json(new { valor }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ValidaCod(string CODIGO)
        {
            bool valid = true;
            string message = "";

            if (_hospitalesBlo.GetCod(CODIGO).Any())
            {
                valid = false;
                message = "Ese codigo de Hospital ya existe";
            }

            return valid ? Json(new { valid }, JsonRequestBehavior.AllowGet)
                         : Json(new { valid, message }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// OBTENER DEPARTAMENTOS POR PAIS///
        /// </summary>
        /// <param name="pais"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DepartamentosXPais(int pais)
        {
            try
            {
                var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
                         .Where(x => x.ID_PAIS == pais)
                         .Select(x => new
                         {
                             x.ID,
                             x.DESCRIPCION
                         }).ToList();

                return Json(new { departamentos }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }


        /// <summary>
        /// OBTENER MUNICIPIOS POR DEPARTAMENTO /// 
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult MunicipiosXDepartamento(int depto)
        {
            try
            {
                var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
                         .Where(x => x.ID_DEPARTAMENTO == depto)
                         .Select(x => new
                         {
                             x.ID,
                             x.DESCRIPCION
                         }).ToList();

                return Json(new { municipios }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }

        /// <summary>
        /// OBTENER ANIDACION DE PAIS, DEPARTAMENTO, MUNICIPIO Y URBANIZACION ///
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>

        /// <returns></returns>
        [HttpPost]
        public JsonResult GetDetpMuni(int pais, int depto)
        {
            try
            {
                var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
                                     .Where(x => x.ID_PAIS == pais)
                                     .Select(x => new
                                     {
                                         x.ID,
                                         x.DESCRIPCION
                                     }).ToList();

                var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
                                 .Where(x => x.ID_DEPARTAMENTO == depto)
                                 .Select(x => new
                                 {
                                     x.ID,
                                     x.DESCRIPCION
                                 }).ToList();

                return Json(new { departamentos, municipios }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }
        }

        [HttpPost]
        public JsonResult SaveHospital(ADM_HOSPITALES data)
        {

            ADM_HOSPITALES Hospital = new ADM_HOSPITALES();
            List<ADM_HOSPITALES> Hospitales = new List<ADM_HOSPITALES>();
            int id = 0;
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                Hospital.CODIGO = data.CODIGO;
                _hospitalesBlo.ValidarSave(data.ID);
                if (data.ID != 0)

                {
                    Hospital = _hospitalesBlo.GetById(data.ID);
                    Hospital.ACTUALIZADO_EN = DateTime.Now;
                    Hospital.ACTUALIZADO_POR = GetUserInfo().ID;

                }
                else
                {
                    Hospital.CREADO_EN = DateTime.Now;
                    Hospital.CREADO_POR = GetUserInfo().ID;

                }
                Hospital.NOMBRE = data.NOMBRE;
                Hospital.ID_PAIS = data.ID_PAIS;
                Hospital.ID_DEPARTAMENTO = data.ID_DEPARTAMENTO;
                Hospital.ID_MUNICIPIO = data.ID_MUNICIPIO;
                Hospital.DIRECCION = data.DIRECCION;

                _hospitalesBlo.Save(Hospital);
                id = Hospital.ID;
                Hospitales = _hospitalesBlo.GetAll();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje, id, Hospitales }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _examenesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                Expression<Func<PAT_EXAMEN_ESTADOS, bool>> condicion = p => p.ID_EXAMEN == id;

                foreach (var item in _examenesEstadoBlo.GetAllSearch(condicion))
                {
                    _examenesEstadoBlo.Remove(item.ID);
                }
                _examenesBlo.Remove(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult _VerSeguimiento(int id)
        {
            string mensaje = "";
            List<PAT_EXAMEN_ESTADOS> estados = new List<PAT_EXAMEN_ESTADOS>();
            List<SEG_ROL_USUARIO> usuarios = new List<SEG_ROL_USUARIO>();
            try
            {
                _examenesBlo.ValidarPermiso(SEG_PERMISO.VERSEGUIMIENTO);

                Expression<Func<PAT_EXAMEN_ESTADOS, bool>> condicion = p => p.ID_EXAMEN == id;

                estados = _examenesEstadoBlo.GetAllSearch(condicion);
                usuarios = _rolUsuarioBlo.GetAll();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }

            ViewBag.mensaje = mensaje;
            ViewBag.usuarios = usuarios;


            return View(estados);
        }

    }
}