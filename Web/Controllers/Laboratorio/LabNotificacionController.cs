using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Laboratorio;
using Blo.Seguridad;
using Model;
using Ninject;
using Blo;
using Web.Controllers;
using System.IO;

namespace Web.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabNotificacionController : BaseController
    {
        [Inject]
        public INotificacionesBlo _notificacionesBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult _LoadNotas()
        {
            List<PAT_NOTIFICACIONES> Notificacion = new List<PAT_NOTIFICACIONES>();
            List<SEG_ROL_USUARIO> contactos = new List<SEG_ROL_USUARIO>();
            long total = 0;
            int id_usuario = 0;
            try
            {
                Notificacion = _notificacionesBlo.NotasbyID(GetUserInfo().ID);
                total = _notificacionesBlo.GetCount();
                id_usuario = GetUserInfo().ID;
                contactos = _rolUsuarioBlo.GetDatosDetalle("ESTADO", "Activo");
            }
            catch (Exception ex)
            {
                log.Error(ex);

            }
            ViewBag.contactos = contactos;
            ViewBag.total = total;
            ViewBag.id_usuario = id_usuario;
            return View(Notificacion);
        }


        [HttpPost]
        public ActionResult Save(HttpPostedFileBase chatArchivos, int[] chatContactos, string chatMensaje)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                Byte[] Adjunto = null;
                String ExtensionArchivo = null;

                if (chatArchivos != null)
                {
                    ExtensionArchivo = Path.GetExtension(chatArchivos.FileName).ToUpper();
                    Stream str = chatArchivos.InputStream;
                    BinaryReader Br = new BinaryReader(str);
                    Adjunto = Br.ReadBytes((Int32)str.Length);
                }

                foreach (var idcontacto in chatContactos)
                {
                    PAT_NOTIFICACIONES Notificacion = new PAT_NOTIFICACIONES();
                    Notificacion.DESCRIPCION = chatMensaje;
                    Notificacion.ID_USUARIO = GetUserInfo().ID;
                    Notificacion.FECHA_CREACION = DateTime.Now;

                    if (chatArchivos != null)
                    {
                        Notificacion.ARCHIVO_NOMBRE = chatArchivos.FileName.Length > 100 ? chatArchivos.FileName.Substring(1, 100) : chatArchivos.FileName;
                        Notificacion.ARCHIVO = Adjunto;
                        Notificacion.ARCHIVO_TIPO = ExtensionArchivo;
                    }

                    Notificacion.ID_REMITENTE = idcontacto;
                    Notificacion.ESTADO = "N";
                    _notificacionesBlo.Save(Notificacion);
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
        /// DESCARGAR DOCUMENTO VINCULADO A UN ROS //
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>       
        public FileResult DescargarArchivo(long id)
        {
            PAT_NOTIFICACIONES archivo = new PAT_NOTIFICACIONES();
            try
            {
                archivo = _notificacionesBlo.GetById(id);
                return File(archivo.ARCHIVO, archivo.ARCHIVO_TIPO, archivo.ARCHIVO_NOMBRE);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }

        }


        [HttpPost]
        public JsonResult Atendido(int id)
        {
            PAT_NOTIFICACIONES Notificacion = new PAT_NOTIFICACIONES();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                Notificacion = _notificacionesBlo.GetById(id);

                Notificacion.ESTADO = "A";

                _notificacionesBlo.Save(Notificacion);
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
                _notificacionesBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _notificacionesBlo.Remove(id);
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