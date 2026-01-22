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
using System.IO;

namespace View.Controllers.Administracion
{
    [NoCache]
    [Autorizacion]
    public class AdmAseguradoraController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IAseguradoraBlo _aseguradoraBlo { get; set; }

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetAseguradora(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _aseguradoraBlo.GetDatosGrid(out total, page, limit, sortBy, direction).Select(x=> new { x.ID,x.NOMBRE });

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpPost]
        public JsonResult Save(HttpPostedFileBase documento, ADM_ASEGURADORAS data)
        {
            ADM_ASEGURADORAS Aseguradora = new ADM_ASEGURADORAS();
            string mensaje = PropertiesBlo.msgExito;

            var listaNombres = _aseguradoraBlo.GetNombre(data.NOMBRE);

            try
            {
                _aseguradoraBlo.ValidarSave(data.ID);
                if (data.ID != 0)
                    Aseguradora = _aseguradoraBlo.GetById(data.ID);

                if (!listaNombres.Where(n => n.ID != data.ID).Any())
                {
                    Aseguradora.NOMBRE = data.NOMBRE;

                    if (documento != null)
                    {
                        String ExtensionArchivo = Path.GetExtension(documento.FileName).ToUpper();

                        if (ExtensionArchivo == ".PDF" || ExtensionArchivo == ".DOC" || ExtensionArchivo == ".DOCX" || ExtensionArchivo == ".XLS" || ExtensionArchivo == ".XLSX" || ExtensionArchivo == ".PNG" || ExtensionArchivo == ".JPG" || ExtensionArchivo == ".GIF")
                        {
                            Stream str = documento.InputStream;
                            BinaryReader Br = new BinaryReader(str);
                            Byte[] Adjunto = Br.ReadBytes((Int32)str.Length);

                            if (data.ID != 0)
                            {
                                Aseguradora.ARCHIVO = Adjunto;
                                Aseguradora.TIPO_ARCHIVO = ExtensionArchivo;
                                Aseguradora.NOMBRE_ARCHIVO = documento.FileName;

                            }

                        }
                        else
                        {
                            mensaje = "Formato de Archivo no válido. Los tipos de archivo permitidos son: .PDF, .DOC, .DOCX, .XLS, .XLSX, .PNG, ,JPEG,.JPG, .GIF";
                        }

                    }
                    _aseguradoraBlo.Save(Aseguradora);

                }
                else
                {
                    mensaje = "Esa Aseguradora Ya Existe!";
                }
                
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json( mensaje, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Remove(int id)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _aseguradoraBlo.ValidarPermiso(SEG_PERMISO.ELIMINAR);
                _aseguradoraBlo.Remove(id);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }



        /// <summary>
        /// DESCARGAR DOCUMENTO VINCULADO A UNA ASEGURADORA //
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>       
        public FileResult DescargarArchivo(long id)
        {


            ADM_ASEGURADORAS archivo = new ADM_ASEGURADORAS();
            try
            {
                archivo = _aseguradoraBlo.GetById(id);
                return File(archivo.ARCHIVO,archivo.TIPO_ARCHIVO,archivo.NOMBRE_ARCHIVO);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }

        }

        [HttpPost]
        public JsonResult ValidaNombre(string NOMBRE)
        {
            bool valid = true;
            string message = "";

            if (_aseguradoraBlo.GetNombre(NOMBRE).Any())
            {
                valid = false;
                message = "Esa Aseguradora ya existe";
            }

            return valid ? Json(new { valid }, JsonRequestBehavior.AllowGet)
                         : Json(new { valid, message }, JsonRequestBehavior.AllowGet);
        }



    }
}
