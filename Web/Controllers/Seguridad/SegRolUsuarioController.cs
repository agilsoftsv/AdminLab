using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Blo.Seguridad;
using System.Configuration;
using Web.Controllers;
using Blo;
using System.IO;
using System.Net;
using Blo.Administracion;
using System.Transactions;

namespace View.Controllers.Seguridad
{
    [NoCache]
    [Autorizacion]
    public class SegRolUsuarioController : BaseController
    {
        /// <summary>
        /// Propiedades que representan el objeto principal de acceso a logica del negocio.
        /// </summary>
        private readonly IRolUsuarioBlo _rolUsuarioBlo;
        private readonly IRolBlo _rolBlo;
        private readonly IClientesBlo _clientesBlo;
        private readonly IHospitalesBlo _hospitalesBlo;
        private readonly IUsuarioClienteBlo _usuarioClienteBlo;
        private readonly IUsuarioHospitalBlo _usuarioHospitalBlo;
        private readonly IColaboradoresBlo _colaboradoresBlo;
        /// <summary>
        /// Constructor que permite la inyeccion de los objetos de acceso a 
        /// logica del nogocio utilizados por el controlador
        /// </summary>
        public SegRolUsuarioController(IRolUsuarioBlo rolUsuarioBlo, IRolBlo rolBlo, IClientesBlo clientesBlo,
            IHospitalesBlo hopitalesBlo, IUsuarioClienteBlo usuarioClienteBlo, IUsuarioHospitalBlo usuarioHospitalBlo, IColaboradoresBlo colaboradoresBlo)
        {
            _rolUsuarioBlo = rolUsuarioBlo;
            _rolBlo = rolBlo;
            _clientesBlo = clientesBlo;
            _hospitalesBlo = hopitalesBlo;
            _usuarioClienteBlo = usuarioClienteBlo;
            _usuarioHospitalBlo = usuarioHospitalBlo;
            _colaboradoresBlo = colaboradoresBlo;
        }


        public ActionResult Index()
        {
            ViewBag.roles = _rolBlo.GetAll();
            List<ADM_CLIENTES> clitentes = _clientesBlo.GetAll();
            List<ADM_COLABORADORES> colaboradores = _colaboradoresBlo.GetAll();
            ViewBag.doctores = clitentes;
            ViewBag.clientes = clitentes;
            ViewBag.hospitales = _hospitalesBlo.GetAll();
            ViewBag.colaboradores = colaboradores;

            return View();
        }


        [HttpGet]
        public JsonResult GetRolUsuarios(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                var listaHispitales = _usuarioHospitalBlo.GetAll(true).Select(x => new
                {
                    x.ID_HOSPITALES,
                    x.ID_USUARIO,
                    HOSPITAL = x.ADM_HOSPITALES.NOMBRE
                });

                var listaClientes = _usuarioClienteBlo.GetAll(true).Select(x => new
                {
                    x.ID_CLIENTES,
                    x.ID_USUARIO,
                    CLIENTE = x.ADM_CLIENTES.NOMBRE
                });

                int total = 0;
                var records = _rolUsuarioBlo.GetDatosGrid(out total, page, limit, sortBy, direction, true)
                             .Select(x => new
                             {
                                 x.ID,
                                 x.ID_ROL,
                                 x.USUARIO,
                                 x.NOMBRE,
                                 x.CORREO,
                                 x.ID_DOCTOR,
                                 x.IS_DOCTOR,
                                 x.IS_PATOLOGO,
                                 x.IS_COLABORADOR,
                                 x.ID_COLABORADOR,
                                 NOMBREROL = x.SEG_ROL.NOMBRE,
                                 NombreApellido = x.NOMBRE,
                                 x.ESTADO,
                                 ID_HOSPITALES = listaHispitales.Where(z => z.ID_USUARIO == x.ID).Select(z => z.ID_HOSPITALES),
                                 ID_CLIENTES = listaClientes.Where(z => z.ID_USUARIO == x.ID).Select(z => z.ID_CLIENTES)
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
        public JsonResult Save(SEG_ROL_USUARIO data, int[] ID_CLIENTE, int[] ID_HOSPITAL)
        {
            SEG_ROL_USUARIO segRol = new SEG_ROL_USUARIO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _rolUsuarioBlo.ValidarSave(data.ID);



                using (var scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(3600)))
                //using (TransactionScope scope = new TransactionOptions())
                {
                    if (data.ID != 0)
                    {
                        segRol = _rolUsuarioBlo.GetById(data.ID);
                    }
                    else
                    {
                        WebClient wc = new WebClient();

                        Byte[] Adjunto = wc.DownloadData(Server.MapPath("~/content/tema/img/user.png"));
                        segRol.FOTO = Adjunto;
                        segRol.FOTO_TIPO = ".PNG";
                        segRol.CLAVE = GetSHA(data.CLAVE);
                        segRol.USUARIO = data.USUARIO;

                    }

                    segRol.ID_ROL = data.ID_ROL;
                    segRol.NOMBRE = data.NOMBRE;
                    segRol.CORREO = data.CORREO;
                    segRol.IS_DOCTOR = data.IS_DOCTOR;
                    segRol.IS_COLABORADOR = data.IS_COLABORADOR;

                    if (data.IS_DOCTOR)
                        segRol.ID_DOCTOR = data.ID_DOCTOR;
                    else
                        segRol.ID_DOCTOR = null;

                    segRol.IS_PATOLOGO = data.IS_PATOLOGO == null ? false : data.IS_PATOLOGO;

                    if (data.IS_COLABORADOR)
                        segRol.ID_COLABORADOR = data.ID_COLABORADOR;
                    else
                        segRol.ID_COLABORADOR = null;

                    segRol.ESTADO = data.ESTADO;

                    _rolUsuarioBlo.Save(segRol);

                    foreach (var item in _usuarioClienteBlo.GetDatosDetalle("ID_USUARIO", segRol.ID))
                    {
                        _usuarioClienteBlo.Remove(item.ID);
                    }

                    foreach (var item in _usuarioHospitalBlo.GetDatosDetalle("ID_USUARIO", segRol.ID))
                    {
                        _usuarioHospitalBlo.Remove(item.ID);
                    }

                    if (ID_CLIENTE != null)
                        foreach (var item in ID_CLIENTE)
                        {
                            SEG_USUARIOS_CLIENTES cliente = new SEG_USUARIOS_CLIENTES();
                            cliente.ID_CLIENTES = item;
                            cliente.ID_USUARIO = segRol.ID;
                            _usuarioClienteBlo.Save(cliente);
                        }

                    if (ID_HOSPITAL != null)
                        foreach (var item in ID_HOSPITAL)
                        {
                            SEG_USUARIOS_HOSPITALES hospital = new SEG_USUARIOS_HOSPITALES();
                            hospital.ID_HOSPITALES = item;
                            hospital.ID_USUARIO = segRol.ID;
                            _usuarioHospitalBlo.Save(hospital);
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


        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _rolUsuarioBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                using (var scope = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeOption.Required))
                {
                    foreach (var item in _usuarioClienteBlo.GetDatosDetalle("ID_USUARIO", id))
                    {
                        _usuarioClienteBlo.Remove(item.ID);
                    }

                    foreach (var item in _usuarioHospitalBlo.GetDatosDetalle("ID_USUARIO", id))
                    {
                        _usuarioHospitalBlo.Remove(item.ID);
                    }

                    _rolUsuarioBlo.Remove(id);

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


        [Autorizacion]
        [HttpPost]
        public JsonResult ValidaUsuario(string usuario)
        {
            bool valid = true;
            string message = "";

            if (_rolUsuarioBlo.GetRolUsuario(usuario).ID > 0)
            {
                valid = false;
                message = "El usuario ya existe";
            }

            return valid ? Json(new { valid }, JsonRequestBehavior.AllowGet)
                         : Json(new { valid, message }, JsonRequestBehavior.AllowGet);
        }




        [HttpPost]
        public JsonResult GuardarContrasena(int ID_cambiar, string CLAVE_ENUEVA)
        {
            SEG_ROL_USUARIO segRol = new SEG_ROL_USUARIO();
            string mensaje = PropertiesBlo.msgExito;


            if (ID_cambiar > 0)
            {
                segRol = _rolUsuarioBlo.GetById(ID_cambiar);

                segRol.CLAVE = GetSHA(CLAVE_ENUEVA);
                _rolUsuarioBlo.Save(segRol);
            }

            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

    }
}