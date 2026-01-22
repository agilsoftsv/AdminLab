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
using Dao;

namespace View.Controllers.Cliente
{
    [NoCache]
    [Autorizacion]
    public class CliExamenesController : BaseController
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

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.hospitales = _hospitalesBlo.GetAll();
            ViewBag.tipoMuestras = _tipoMuestraBlo.GetAll();
            ViewBag.clientes = _clientesBlo.GetAll();
            ViewBag.aseguradoras = _aseguradoraBlo.GetAll();
            ViewBag.patologos = _rolUsuarios.GetPatologos();            
            ViewBag.ID_CLIENTE = GetUserInfo().ID;
            ViewBag.nombreCliente = "";
            var nomcli = _clientesBlo.GetById(GetUserInfo().ID_DOCTOR);
            if (nomcli.ID != 0)
            {
                ViewBag.nombreCliente = _clientesBlo.GetById(GetUserInfo().ID_DOCTOR).NOMBRE.ToUpper();
            }
            ViewBag.metodosPagos = _metodoPagoBlo.GetAll();
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();

            ViewBag.pais = _paisesBlo.GetAll();
            ViewBag.departamento = _departamentoBlo.GetAll();
            ViewBag.municipio = _municipiosBlo.GetAll();

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetExamenes(int? page, int? limit, string sortBy, string direction,  string searchString = null)
        {
            try
            {            
                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "CREADO_EN" : sortBy;
                direction = direction == null ? "desc" : direction;
                var total = 0;
                //.OrderByDescending(x=> x.FECHA_RECIBIDA);
                var cli = GetUserInfo();

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()                       
                        .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString) && c.ID_CLIENTE == cli.ID_DOCTOR && cli.IS_DOCTOR == true)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString) && c.ID_CLIENTE == cli.ID_DOCTOR && cli.IS_DOCTOR == true)
                        .Count();
                }
                else
                {
                    lista = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(c => c.ID_CLIENTE == cli.ID_DOCTOR && cli.IS_DOCTOR == true)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                         .Where(c => c.ID_CLIENTE == cli.ID_DOCTOR && cli.IS_DOCTOR == true)
                        .Count();
                }

                var records = lista
                    //.Where(c => c.ID_CLIENTE == cli.ID_DOCTOR && cli.IS_DOCTOR == true)
                    .Select(x => new
                    {
                        x.ID,
                        x.CODIGO,
                        x.FECHA_RECIBIDA,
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
                        CLIENTE = x.ADM_CLIENTES.NOMBRE,
                        x.DESCRIPCION,
                        x.ID_METODOPAGO,
                        x.PRECIO_PAGO,
                        x.ID_PACIENTE,
                        PACIENTE = _pacienteBlo.GetById(x.ID_PACIENTE).NOMBRE,
                        x.PAGO_CLIENTE,
                        x.PAGO_ASEGURADORA,
                        x.FECHA_PAGO_ASEGURADORA,
                        x.FECHA_PAGO_CLIENTE,
                        x.PORCENTAJE_ASEGURADORA,
                        PATOLOGO = _SQLBDEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE
                    }).ToList();

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        //[HttpPost]
        //public JsonResult Save(PAT_EXAMENES data)
        //{
        //    PAT_EXAMENES Examenes = new PAT_EXAMENES();
        //    string mensaje = PropertiesBlo.msgExito;
        //    try
        //    {
        //        _examenesBlo.ValidarSave(data.ID);

        //        using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
        //        {

        //            if (data.ID != 0)
        //            {
        //                Examenes = _examenesBlo.GetById(data.ID);
        //                Examenes.ACTUALIZADO_EN = DateTime.Now;
        //                Examenes.ACTUALIZADO_POR = GetUserInfo().ID;
        //            }
        //            else
        //            {
        //                Examenes.CREADO_EN = DateTime.Now;
        //                Examenes.CREADO_POR = GetUserInfo().ID;
        //                Examenes.FECHA_RECIBIDA = DateTime.Now;
        //            }

        //            Examenes.ID_HOSPITAL = data.ID_HOSPITAL;
                   
        //            Examenes.ID_PACIENTE = data.ID_PACIENTE;
        //            Examenes.ID_CLIENTE = data.ID_CLIENTE;
        //            Examenes.DIAGNOSTICO_CLINICO = data.DIAGNOSTICO_CLINICO;
        //            Examenes.HISTORIA_CLINICA = data.HISTORIA_CLINICA;
        //            Examenes.TRATAMIENTO = data.TRATAMIENTO;
        //            Examenes.BIOPSIAS_PREVIAS = data.BIOPSIAS_PREVIAS;
        //            Examenes.ID_ASEGURADORA = data.ID_ASEGURADORA;

        //            if (Examenes.ID_TIPO_MUESTRA != data.ID_TIPO_MUESTRA || data.ID==0)
        //            {

        //                var valor = _tipoMuestraBlo.GetById(data.ID_TIPO_MUESTRA,true);

        //                if(valor.PAT_TIPO_EXAMEN.PAT_TIPO_EXAMEN_PRECIOS.Any())
        //                {
        //                    var pprecio= valor.PAT_TIPO_EXAMEN.PAT_TIPO_EXAMEN_PRECIOS.Where(p => p.PREDETERMINADO).FirstOrDefault();
        //                    if(pprecio !=null){
        //                        Examenes.PRECIO_BASE = pprecio.PRECIO.Value;
        //                    }
        //                    else
        //                    {
        //                        Examenes.PRECIO_BASE = data.PRECIO_PAGO;
        //                    }
        //                }

        //                else
        //                {
        //                    Examenes.PRECIO_BASE = data.PRECIO_PAGO;
        //                }
                       
        //            }
        //            Examenes.ID_TIPO_MUESTRA = data.ID_TIPO_MUESTRA;

        //            Examenes.ESTADO = PAT_EXAMENES.ESTADO_NUEVO;
        //            Examenes.ID_PATOLOGO = data.ID_PATOLOGO;
        //            Examenes.DESCRIPCION = data.DESCRIPCION;
                                        
        //            Examenes.ID_METODOPAGO = data.ID_METODOPAGO;
        //            Examenes.PRECIO_PAGO = data.PRECIO_PAGO;

        //            if (data.ESTADO_PAGO !=Examenes.ESTADO_PAGO && data.ESTADO_PAGO == PAT_EXAMENES.PAGO_TOTAL)
        //            {
        //                Examenes.FECHA_PAGO_CLIENTE = DateTime.Now;
        //            }

        //           Examenes.PAGO_CLIENTE = data.PAGO_CLIENTE;
        //           Examenes.PAGO_ASEGURADORA = data.PAGO_ASEGURADORA;
        //            Examenes.PORCENTAJE_ASEGURADORA = data.PORCENTAJE_ASEGURADORA;

        //            if(data.PORCENTAJE_ASEGURADORA==100)
        //            {
        //                Examenes.FECHA_PAGO_CLIENTE = DateTime.Now;
        //                Examenes.ESTADO_PAGO = PAT_EXAMENES.PAGO_TOTAL;
        //                Examenes.APLICO_PAGO_CLIENTE= GetUserInfo().ID;

        //            }
        //            else
        //            {
        //                Examenes.ESTADO_PAGO = data.ESTADO_PAGO;
        //            }
                    

        //            _examenesBlo.Save(Examenes);

        //            //GENERAR CODIGO
        //            //UcBKmq2XE5a1 --- 0.001% de duplicados en 100 millones.
        //            //StringBuilder generaCodigo = new StringBuilder();
        //            //Enumerable.Range(65, 26).Select(e => ((char)e).ToString()).Concat(Enumerable.Range(97, 26).Select(e => ((char)e).ToString())).Concat(Enumerable.Range(0, 10).Select(e => e.ToString())).OrderBy(e => Guid.NewGuid()).Take(12).ToList().ForEach(e => generaCodigo.Append(e));
        //            //Examenes.CODIGO = generaCodigo.ToString();

        //            //GENERAR CODIGO DE BARRA
        //            //context.Response.ContentType = "image/gif";
        //            //if (Examenes.CODIGO.Length > 0)
        //            //{

        //            //    Barcode128 code128 = new Barcode128();
        //            //    code128.CodeType = Barcode.CODE128;
        //            //    code128.ChecksumText = true;
        //            //    code128.GenerateChecksum = true;
        //            //    code128.Code = Examenes.CODIGO;
        //            //    System.Drawing.Bitmap bm = new System.Drawing.Bitmap(code128.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White));
        //            //    //bm.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif);

        //            //    Examenes.CODIGO_BARRA = ImageToByte(bm);
        //            //}

        //            if (data.ID == 0)
        //            {
        //                //Generar codigo 20210106-1
        //                PAT_TIPO_MUESTRA tipoMuestra = _tipoMuestraBlo.GetById(data.ID_TIPO_MUESTRA);
        //                PAT_TIPO_EXAMEN tipoExamen = _tipoExamenBlo.GetById(tipoMuestra.ID_TIPO_EXAMEN);
        //                Examenes.CODIGO = tipoExamen.CODIGO.Trim() + tipoExamen.CORRELATIVO;

        //                //Generar codigo QR
        //                BarcodeWriter br = new BarcodeWriter();
        //                br.Format = BarcodeFormat.QR_CODE;
        //                Bitmap bm = new Bitmap(br.Write(Examenes.CODIGO), 300, 300);
        //                Examenes.CODIGO_BARRA = ImageToByte(bm);

        //                _examenesBlo.Save(Examenes);

        //                //aunmentar correlativo
        //                tipoExamen.CORRELATIVO++;
        //                _tipoExamenBlo.Save(tipoExamen);
   
        //            }

        //            PAT_EXAMEN_ESTADOS estados = new PAT_EXAMEN_ESTADOS();
        //            estados.ESTADO = Examenes.ESTADO;
        //            estados.FECHA = DateTime.Now;
        //            estados.ID_EXAMEN = Examenes.ID;
        //            estados.ID_USUARIO = GetUserInfo().ID;
        //            _examenesEstadoBlo.Save(estados);

        //            scope.Complete();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        mensaje = ex.Message;
        //    }
        //    return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        //}

        //public static byte[] ImageToByte(Image img) { ImageConverter converter = new ImageConverter(); return (byte[])converter.ConvertTo(img, typeof(byte[])); }

        
        //[HttpPost]
        //public JsonResult SaveTipoMuestra(PAT_TIPO_MUESTRA data)
        //{
        //    PAT_TIPO_MUESTRA TipoMuestra = new PAT_TIPO_MUESTRA();
        //   List< PAT_TIPO_MUESTRA> TiposMuestras = new List< PAT_TIPO_MUESTRA>();
        //    int id = 0;
        //    string mensaje = PropertiesBlo.msgExito;
        //    try
        //    {
        //        _tipoMuestraBlo.ValidarSave(data.ID);

        //        TipoMuestra.NOMBRE = data.NOMBRE;
        //        TipoMuestra.ID_TIPO_EXAMEN = data.ID_TIPO_EXAMEN;

        //        _tipoMuestraBlo.Save(TipoMuestra);
        //        id = TipoMuestra.ID;
        //        TiposMuestras = _tipoMuestraBlo.GetAll();
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        mensaje = ex.Message;
        //    }
        //    return Json(new { mensaje, id, TiposMuestras }, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public JsonResult PrecioExamen(int muestra)
        //{
        //    try
        //    {
        //        PAT_TIPO_MUESTRA tipoMuestra = _tipoMuestraBlo.GetById(muestra);
        //        var examen = tipoMuestra.ID_TIPO_EXAMEN;
                
        //        var precios = _SQLBDEntities.PAT_TIPO_EXAMEN_PRECIOS.AsNoTracking()
        //                        .Where(p => p.ID_TIPO_EXAMEN == examen && p.PREDETERMINADO==true)
        //                        .Select(v => v.PRECIO).ToList();

        //        decimal valor =0;

        //        if (precios.Any())
        //            valor = precios.FirstOrDefault().Value;

        //        return Json(new { valor }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        throw new System.ArgumentException("Error al obtener los datos");
        //    }
        //}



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
        //[HttpPost]
        //public JsonResult DepartamentosXPais(int pais)
        //{
        //    try
        //    {
        //        var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
        //                 .Where(x => x.ID_PAIS == pais)
        //                 .Select(x => new
        //                 {
        //                     x.ID,
        //                     x.DESCRIPCION
        //                 }).ToList();

        //        return Json(new { departamentos }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        throw new System.ArgumentException("Error al obtener los datos");
        //    }
        //}


        /// <summary>
        /// OBTENER MUNICIPIOS POR DEPARTAMENTO /// 
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>
        /// <returns></returns>
        //[HttpPost]
        //public JsonResult MunicipiosXDepartamento(int depto)
        //{
        //    try
        //    {
        //        var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
        //                 .Where(x => x.ID_DEPARTAMENTO == depto)
        //                 .Select(x => new
        //                 {
        //                     x.ID,
        //                     x.DESCRIPCION
        //                 }).ToList();

        //        return Json(new { municipios }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        throw new System.ArgumentException("Error al obtener los datos");
        //    }
        //}

        /// <summary>
        /// OBTENER ANIDACION DE PAIS, DEPARTAMENTO, MUNICIPIO Y URBANIZACION ///
        /// </summary>
        /// <param name="pais"></param>
        /// <param name="depto"></param>

        /// <returns></returns>
        //[HttpPost]
        //public JsonResult GetDetpMuni(int pais, int depto)
        //{
        //    try
        //    {
        //        var departamentos = _SQLBDEntities.ADM_CAT_DEPARTAMENTOS
        //                             .Where(x => x.ID_PAIS == pais)
        //                             .Select(x => new
        //                             {
        //                                 x.ID,
        //                                 x.DESCRIPCION
        //                             }).ToList();

        //        var municipios = _SQLBDEntities.ADM_CAT_MUNICIPIOS
        //                         .Where(x => x.ID_DEPARTAMENTO == depto)
        //                         .Select(x => new
        //                         {
        //                             x.ID,
        //                             x.DESCRIPCION
        //                         }).ToList();

        //        return Json(new { departamentos, municipios }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        throw new System.ArgumentException("Error al obtener los datos");
        //    }
        //}

        //[HttpPost]
        //public JsonResult SaveHospital(ADM_HOSPITALES data)
        //{
                            
        //    ADM_HOSPITALES Hospital = new ADM_HOSPITALES();
        //    List<ADM_HOSPITALES> Hospitales = new List<ADM_HOSPITALES>();
        //    int id = 0;
        //    string mensaje = PropertiesBlo.msgExito;
        //    try
        //    {
        //        Hospital.CODIGO = data.CODIGO;
        //        _hospitalesBlo.ValidarSave(data.ID);
        //        if (data.ID != 0)

        //        {
        //            Hospital = _hospitalesBlo.GetById(data.ID);
        //            Hospital.ACTUALIZADO_EN = DateTime.Now;
        //            Hospital.ACTUALIZADO_POR = GetUserInfo().ID;

        //        }
        //        else
        //        {
        //            Hospital.CREADO_EN = DateTime.Now;
        //            Hospital.CREADO_POR = GetUserInfo().ID;

        //        }
        //        Hospital.NOMBRE = data.NOMBRE;
        //        Hospital.ID_PAIS = data.ID_PAIS;
        //        Hospital.ID_DEPARTAMENTO = data.ID_DEPARTAMENTO;
        //        Hospital.ID_MUNICIPIO = data.ID_MUNICIPIO;
        //        Hospital.DIRECCION = data.DIRECCION;

        //        _hospitalesBlo.Save(Hospital);
        //        id = Hospital.ID;
        //        Hospitales = _hospitalesBlo.GetAll();
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        mensaje = ex.Message;
        //    }
        //    return Json(new { mensaje, id, Hospitales }, JsonRequestBehavior.AllowGet);
        //}

        //[HttpPost]
        //public JsonResult Remove(int id)
        //{
        //    string mensaje = PropertiesBlo.msgExito;
        //    try
        //    {
        //        _examenesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
        //        _examenesBlo.Remove(id);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        mensaje = ex.Message;
        //    }
        //    return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        //}


    }
}
