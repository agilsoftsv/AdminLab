using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Blo.Seguridad;
using Ninject;
using Blo;
using System.IO;

namespace Web.Controllers.Seguridad
{
    [NoCache]
    [Autorizacion]
    public class SegPerfilController : BaseController
    {
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; } 

        // GET: Perfil
        public ActionResult Index()
        {

            SEG_ROL_USUARIO model = ((SEG_ROL_USUARIO)Session["User"]);

            return View(model);
        }

        public JsonResult GuardarContrasena(string contrasena)
        {
            string mensaje="";
          
            try
            {
                SEG_ROL_USUARIO usuario = _rolUsuarioBlo.GetById(((SEG_ROL_USUARIO)Session["User"]).ID);

                usuario.CLAVE = GetSHA(contrasena);
                _rolUsuarioBlo.Save(usuario);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);           
        }

        /// <summary>
        /// GUARDAR LA IMAGEN DEL USUARIO EN FORMATO BINARIO ////
        /// </summary>
        /// <param name="Archivos"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveImagen(HttpPostedFileBase Archivos)
        {
            SEG_ROL_USUARIO ImagenUsuario = new SEG_ROL_USUARIO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                String ExtensionArchivo = Path.GetExtension(Archivos.FileName).ToUpper();


                if ( ExtensionArchivo == ".PNG" || ExtensionArchivo == ".JPG" || ExtensionArchivo == ".GIF")
                {
                    
                    Stream str = Archivos.InputStream;
                    BinaryReader Br = new BinaryReader(str);
                    Byte[] Adjunto = Br.ReadBytes((Int32)str.Length);

                    ImagenUsuario =  GetUserInfo();


                    ImagenUsuario.FOTO_TIPO = ExtensionArchivo;
                    ImagenUsuario.FOTO= Adjunto ;

                    _rolUsuarioBlo.Save(ImagenUsuario);
                }
                else
                {
                    mensaje = "Formato de Archivo no válido. Los tipos de archivo permitidos son: .PNG, .JPEG,.JPG, .GIF";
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
        /// GUARDAR LA IMAGEN DEL USUARIO EN FORMATO BINARIO ////
        /// </summary>
        /// <param name="Firma"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Savefirma(HttpPostedFileBase Firma)
        {
            SEG_ROL_USUARIO FirmaUsuario = new SEG_ROL_USUARIO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {

                String ExtensionArchivo = Path.GetExtension(Firma.FileName).ToUpper();


                if (ExtensionArchivo == ".PNG" || ExtensionArchivo == ".JPG" || ExtensionArchivo == ".GIF")
                {

                    Stream str = Firma.InputStream;
                    BinaryReader Br = new BinaryReader(str);
                    Byte[] Adjunto = Br.ReadBytes((Int32)str.Length);

                    FirmaUsuario = GetUserInfo();


                    FirmaUsuario.FIRMA_TIPO = ExtensionArchivo;
                    FirmaUsuario.FIRMA = Adjunto;

                    _rolUsuarioBlo.Save(FirmaUsuario);
                }
                else
                {
                    mensaje = "Formato de Archivo no válido. Los tipos de archivo permitidos son: .PNG, .JPEG,.JPG, .GIF";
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