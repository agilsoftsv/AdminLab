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

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmExamenesController : BaseController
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
        public IExamenCambioPrecioBlo _cambioPrecioBlo { get; set; }

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.hospitales = _hospitalesBlo.GetAll();
            ViewBag.tipoMuestras = _tipoMuestraBlo.GetAll();
            ViewBag.clientes = _clientesBlo.GetAll();
            ViewBag.aseguradoras = _aseguradoraBlo.GetAll();
            ViewBag.patologos = _rolUsuarios.GetPatologos();
            //ViewBag.ID_PACIENTE = id;
          //  ViewBag.nombrePaciente = _pacienteBlo.GetById(id).NOMBRE.ToUpper();
            ViewBag.metodosPagos = _metodoPagoBlo.GetAll();
            ViewBag.tipoExamen = _tipoExamenBlo.GetAll();
            ViewBag.pais = _paisesBlo.GetAll();
            ViewBag.departamento = _departamentoBlo.GetAll();
            ViewBag.municipio = _municipiosBlo.GetAll();
            ViewBag.sucursales = _sucursalBlo.GetAll();
            ViewBag.pacientes = _pacienteBlo.GetAll();

            

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetExamenes(int? page, int? limit, string sortBy,  string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _examenesBlo.GetExamenesAdmin(out total, page, limit, sortBy, direction, searchString);
                              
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
                    }
                   
                    Examenes.ID_ASEGURADORA = data.ID_ASEGURADORA;                   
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
                    _examenesBlo.Save(Examenes);                                                                             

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
                var examen = tipoMuestra.ID_TIPO_EXAMEN;

                var precios = _SQLBDEntities.PAT_TIPO_EXAMEN_PRECIOS.AsNoTracking()
                                .Where(p => p.ID_TIPO_EXAMEN == examen && p.PREDETERMINADO == true)
                                .Select(v => v.PRECIO).ToList();

                decimal valor = 0;

                if (precios.Any())
                    valor = precios.FirstOrDefault().Value;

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

                        if(data.ESTADO_SOLICITUD!=0)
                        {                            
                            Cambio.ESTADO_SOLICITUD = data.ESTADO_SOLICITUD;                        
                            Cambio.ID_USUARIO_AUTORIZA = GetUserInfo().ID; 
                            Cambio.FECHA_AUTIROZA = DateTime.Now;
                            Cambio.PRECIO_AUTORIZA = data.PRECIO_AUTORIZA;
                            Cambio.OBSERVACION = data.OBSERVACION;
                        }
                        
                    }


                    _cambioPrecioBlo.Save(Cambio);


                    //Guardar Estado examen
                    PAT_EXAMEN_ESTADOS estado = new PAT_EXAMEN_ESTADOS();

                    estado.ESTADO = "SOLICITO CAMBIO DE PRECIO";
                    estado.FECHA = DateTime.Now;
                    estado.ID_EXAMEN = data.ID_EXAMEN;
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

        /// <summary>
        /// OBTIENE LA CANTIDAD DE SOLICITUDES DE CAMBIO DE PRECIO POR EXAMEN
        /// </summary>
        /// <param name="exam"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Solicitudes(int exam)
        {
            try
            {
                var sol = _cambioPrecioBlo.GetCambios(exam).Where(z => z.ESTADO_SOLICITUD == 0 && z.ID_EXAMEN == exam).Count();
                                    
                return Json(new { sol }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al obtener los datos");
            }

        }




    }
}
