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

namespace View.Controllers.Historico
{
    [NoCache]
    [Autorizacion]
    public class HisExamenesController : BaseController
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
            //ViewBag.nombreCliente = "";
            //var nomcli = _clientesBlo.GetById(GetUserInfo().ID_DOCTOR);
            //if (nomcli.ID != 0)
            //{
            //    ViewBag.nombreCliente = _clientesBlo.GetById(GetUserInfo().ID_DOCTOR).NOMBRE.ToUpper();
            //}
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
        public JsonResult GetExamenes(int? page, int? limit, string sortBy, string direction, string searchString = null)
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
                        .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString) )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString) )
                        .Count();
                }
                else
                {
                    lista = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(c => c.ESTADO=="FINALIZADO")
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                         .Where(c => c.ESTADO == "FINALIZADO")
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


        [HttpGet]
        public JsonResult GetPositivos(int? page, int? limit, string sortBy, string direction, string searchString = null)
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
                        .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(c => (c.CODIGO + " " + c.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString))
                        .Count();
                }
                else
                {
                    lista = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(c => c.ESTADO == "FINALIZADO" && c.ES_POSITIVO==true)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLBDEntities.PAT_EXAMENES.AsNoTracking()
                         .Where(c => c.ESTADO == "FINALIZADO" && c.ES_POSITIVO == true)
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
        //public JsonResult ValidaCod(string CODIGO)
        //{
        //    bool valid = true;
        //    string message = "";

        //    if (_hospitalesBlo.GetCod(CODIGO).Any())
        //    {
        //        valid = false;
        //        message = "Ese codigo de Hospital ya existe";
        //    }

        //    return valid ? Json(new { valid }, JsonRequestBehavior.AllowGet)
        //                 : Json(new { valid, message }, JsonRequestBehavior.AllowGet);
        //}



    }
}