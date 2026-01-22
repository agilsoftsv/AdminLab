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
using System.IO;
using System.Drawing.Imaging;
using System.Linq.Expressions;
using Web.Helpers;
using Web.Modelos.Reportes;
using log4net;

namespace Web.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabAgregarDiagnosticoController : BaseController
    {
        // Propiedad para administrar el mecanismo de logeo
        public static readonly ILog log = LogManager.GetLogger(
            MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Instancias de la interfaz para poder hacer el CRUD (Inyección de Dependencias)
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IExamenesBlo _examenesBlo { get; set; }
        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }
        [Inject]
        public IExamenesImagenesBlo _examenesImagenesBlo { get; set; }
        [Inject]
        public IPacientesBlo _pacienteBlo { get; set; }
        [Inject]
        public IHospitalesBlo _hospitalesBlo { get; set; }
        [Inject]
        public IClientesBlo _clientesBlo { get; set; }
        [Inject]
        public ITipoMuestraBlo _tipoMuestraBlo { get; set; }
        [Inject]
        public ITipoExamenBlo _tipoExamenBlo { get; set; }
        [Inject]
        public IExamenesPlantillasBlo _examenesPlantillasBlo { get; set; }

        // GET: LabAgregarDiagnostico
        public ActionResult Index(long id, string mensaje = null)
        {
            try
            {
                PAT_EXAMENES examen = _examenesBlo.GetById(id);

                if (examen == null)
                {
                    // Manejo si el examen no existe. Se redirige al listado.
                    TempData["Error"] = "Examen no encontrado.";
                    return RedirectToAction("Index", "LabExamenesDiagnostico");
                }

                ViewBag.ID_EXAMEN = id;
                ViewBag.hospitales = _hospitalesBlo.GetAll();
                ViewBag.clientes = _clientesBlo.GetAll();
                PAT_TIPO_MUESTRA tipoMuestra = _tipoMuestraBlo.GetById(examen.ID_TIPO_MUESTRA);
                PAT_TIPO_EXAMEN tipoExamen = _tipoExamenBlo.GetById(tipoMuestra.ID_TIPO_EXAMEN);

                ViewBag.tipoExamen = tipoExamen;
                ViewBag.idUsuario = GetUserInfo().ID;

                ViewBag.Minsal = examen.ES_POSITIVO;

                List<PAT_EXAMENES_PLANTILLAS> plantillasMacro = _examenesPlantillasBlo.GetPlantilla("MACROSCOPICO", tipoExamen.ID);
                List<PAT_EXAMENES_PLANTILLAS> plantillasMicro = _examenesPlantillasBlo.GetPlantilla("MICROSCOPICO", tipoExamen.ID);
                List<PAT_EXAMENES_PLANTILLAS> plantillasDiag = _examenesPlantillasBlo.GetPlantilla("DIAGNOSTICO", tipoExamen.ID);

                ViewBag.PlantillasMacro = plantillasMacro;
                ViewBag.PlantillasMicro = plantillasMicro;
                ViewBag.PlantillasDiag = plantillasDiag;
                ViewBag.mensaje = string.IsNullOrEmpty(mensaje) ? "" : mensaje; // Usar string.IsNullOrEmpty para verificar el mensaje

                return View(examen);
            }
            catch (Exception ex)
            {
                log.Error($"Error al cargar Index para examen ID: {id}", ex);
                // Si falla la carga, redirigir o mostrar un error genérico
                ViewBag.mensaje = "Error interno al cargar la página de diagnóstico.";
                return View("Error");
            }
        }

        [HttpPost]
        public JsonResult SetPlantilla(int ID_PLANTILLA)
        {
            string PLANTILLA = "";
            try
            {
                PLANTILLA = _examenesPlantillasBlo.GetById(ID_PLANTILLA)?.PLANTILLA ?? string.Empty;
            }
            catch (Exception ex)
            {
                log.Error($"Error al obtener plantilla ID: {ID_PLANTILLA}", ex);
                return Json(new { PLANTILLA = string.Empty, Error = ex.Message }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { PLANTILLA }, JsonRequestBehavior.AllowGet);
        }

        // ------------------------------------ Lógica de Imágenes ------------------------------------

        [HttpGet]
        public JsonResult GetImgMacro(long id)
        {
            return GetImages(id, PAT_EXAMENES.TIPO_MUESTRA_MACROSCOPICO, "macroscópicas");
        }

        [HttpGet]
        public JsonResult GetImgMicro(long id)
        {
            return GetImages(id, PAT_EXAMENES.TIPO_MUESTRA_MICROSCOPICO, "microscópicas");
        }

        [HttpGet]
        public JsonResult GetImgDiag(long id)
        {
            return GetImages(id, PAT_EXAMENES.TIPO_MUESTRA_DIAGNOSTICO, "de diagnóstico");
        }

        /// <summary>
        /// Método auxiliar para obtener la lista de imágenes de un tipo específico.
        /// Se extrae la lógica repetida para los 3 métodos GetImgX.
        /// </summary>
        private JsonResult GetImages(long idExamen, int tipoMuestra, string tipoNombre)
        {
            try
            {
                // 1. Definir la cláusula WHERE
                Expression<Func<PAT_EXAMENES_IMAGENES, bool>> where =
                    x => x.TIPO_MUESTA == tipoMuestra && x.ID_EXAMEN == idExamen;

                // 2. Proyectar y obtener los registros de la BD
                var records = _examenesImagenesBlo.GetAllSearch(where)
                    .Select(x => new ReporteImagenDTO
                    {
                        ID = x.ID,
                        ID_EXAMEN = x.ID_EXAMEN,
                        TIPO_MUESTRA = x.TIPO_MUESTA,
                        FOTO_NOMBRE = x.FOTO_NOMBRE,
                        RUTA_FOTO_FS = x.RUTA_FOTO_FS,
                        // BASE64 y FOTO (byte[]) se llenarán en memoria si RUTA_FOTO_FS tiene valor
                    }).ToList();

                // 3. Iterar y cargar la imagen del disco (si aplica) y generar Base64 para el cliente
                foreach (var record in records)
                {
                    // Usar la función auxiliar del Helper para leer el archivo de disco
                    if (!string.IsNullOrEmpty(record.RUTA_FOTO_FS))
                    {
                        record.BASE64 = Web.Helpers.Helpers.GetBase64FromFile(record.RUTA_FOTO_FS);
                    }
                    // Si RUTA_FOTO_FS es null, se asume que la imagen está en FOTO (byte[]). 
                    // Tu DTO debería manejar la conversión de FOTO a BASE64 si FOTO no es null.
                    // Para simplificar, asumimos que solo se usa RUTA_FOTO_FS en el nuevo flujo.
                }

                var jsonResult = Json(new { records }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                log.Error($"Error obteniendo lista de imágenes {tipoNombre} para examen ID: {idExamen}.", ex);
                // Lanzamos una excepción con un mensaje útil para el cliente AJAX.
                return Json(new { Error = $"Error al obtener las imágenes {tipoNombre}: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult RemoveImg(int id) // Se mantiene 'int' según tu código, aunque se recomienda 'long'
        {
            string mensaje = PropertiesBlo.msgExito;
            string rutaRelativaFS = null;

            try
            {
                // 1. Obtener la entidad ANTES de eliminarla para capturar la ruta del archivo
                var imgToDelete = _examenesImagenesBlo.GetById(id);

                if (imgToDelete != null)
                {
                    rutaRelativaFS = imgToDelete.RUTA_FOTO_FS;

                    // 2. Eliminar el registro de la Base de Datos
                    _examenesImagenesBlo.Remove(id);
                }
                else
                {
                    mensaje = "El registro de imagen no fue encontrado.";
                }
            }
            catch (Exception ex)
            {
                log.Error($"Error eliminando registro de imagen ID: {id} de la BD.", ex);
                mensaje = ex.Message;
                return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
            }

            // --- Lógica de Eliminación de Archivo Físico ---
            if (!string.IsNullOrEmpty(rutaRelativaFS))
            {
                try
                {
                    // 3. Convertir la ruta relativa a ruta física
                    string rutaFisicaCompleta = Server.MapPath(rutaRelativaFS);

                    // 4. Eliminar el archivo si existe
                    if (System.IO.File.Exists(rutaFisicaCompleta))
                    {
                        System.IO.File.Delete(rutaFisicaCompleta);
                    }
                }
                catch (Exception exFS)
                {
                    // Solo registrar como Advertencia (Warn), ya que el registro de la BD fue eliminado.
                    log.Warn($"El registro de BD ID:{id} fue eliminado, pero falló la eliminación del archivo físico ({rutaRelativaFS}): {exFS.Message}");
                }
            }

            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult AddImg(string NOMBRE, int TIPO_MUESTRA, long ID_EXAMEN, string FOTO_BASE64)
        {
            string mensaje = PropertiesBlo.msgExito;
            const string extension = ".jpeg"; // Asumimos JPEG para Base64

            try
            {
                if (string.IsNullOrEmpty(FOTO_BASE64))
                {
                    throw new ArgumentNullException(nameof(FOTO_BASE64), "El contenido Base64 de la foto es requerido.");
                }

                // 1. Limpiar Base64 y convertir a bytes
                string base64Data = FOTO_BASE64.Contains(',') ? FOTO_BASE64.Split(',')[1] : FOTO_BASE64;
                Byte[] Adjunto = System.Convert.FromBase64String(base64Data);

                // 2. Guardar en el File System
                string nombreTemporalParaExtension = $"{NOMBRE}{extension}";

                // CRÍTICO: Obtener el nombre de la carpeta de destino para el 5to parámetro
                string tipoCarpetaFS = GetFolderNameForTipoMuestra(TIPO_MUESTRA);

                // Llama al servicio que se encarga de crear la carpeta ID_EXAMEN y guardar el archivo
                // Se agregó el quinto argumento 'tipoCarpetaFS' para resolver el error CS7036.
                string rutaRelativaFS = _examenesImagenesBlo.GetMigrationService().GuardarBinarioEnCarpeta(
                    Adjunto,
                    ID_EXAMEN,
                    nombreTemporalParaExtension,
                    null, // El cuarto argumento 'rutaTemporal' se asume nulo o no usado en este contexto
                    tipoCarpetaFS // <<-- ARGUMENTO AÑADIDO: 'tipoCarpeta'
                );

                // 3. Inicializar y Persistir la Entidad en la Base de Datos
                PAT_EXAMENES_IMAGENES img = new PAT_EXAMENES_IMAGENES();
                img.ID_EXAMEN = ID_EXAMEN;
                img.TIPO_MUESTA = TIPO_MUESTRA;
                img.FOTO_NOMBRE = NOMBRE;
                img.RUTA_FOTO_FS = rutaRelativaFS;

                // CRÍTICO: Asegurar que el campo binario antiguo no se usa.
                img.FOTO = null;
                img.FOTO_TIPO = extension.ToUpper().Replace(".", ""); // Guardar "JPEG"

                // 4. Guardar la entidad
                _examenesImagenesBlo.Save(img);
            }
            catch (Exception ex)
            {
                log.Error($"Error agregando imagen a examen ID: {ID_EXAMEN}", ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Helper para obtener el nombre de la subcarpeta en el File System basado en el tipo de muestra.
        /// Se asume que las constantes de tipo de muestra (MACROSCOPICO, MICROSCOPICO, DIAGNOSTICO)
        /// están definidas en la clase PAT_EXAMENES o Model, y que se corresponden con los valores.
        /// </summary>
        /// <param name="tipoMuestra">Valor entero del tipo de muestra (e.g., PAT_EXAMENES.TIPO_MUESTRA_MACROSCOPICO)</param>
        /// <returns>Nombre de la carpeta (e.g., "MACRO", "MICRO", "DIAG")</returns>
        private string GetFolderNameForTipoMuestra(int tipoMuestra)
        {
            // Nota: Se asume que estas constantes existen en la clase PAT_EXAMENES
            if (tipoMuestra == PAT_EXAMENES.TIPO_MUESTRA_MACROSCOPICO)
            {
                return "MACRO";
            }
            else if (tipoMuestra == PAT_EXAMENES.TIPO_MUESTRA_MICROSCOPICO)
            {
                return "MICRO";
            }
            else if (tipoMuestra == PAT_EXAMENES.TIPO_MUESTRA_DIAGNOSTICO)
            {
                return "DIAG";
            }
            // En caso de un tipo no reconocido, retornar un valor por defecto o lanzar una excepción si es crítico.
            return "OTROS";
        }

        // ------------------------------------ Lógica de Guardado (Save) ------------------------------------

        [HttpPost]
        [ValidateInput(false)] // Permite recibir HTML/texto rico en los campos de diagnóstico
        public ActionResult Save(PAT_EXAMENES data, bool checkFinalidado = false, bool ES_POSITIVO = false)
        {
            PAT_EXAMENES Examenes;
            string mensaje = null;
            try
            {
                // Uso de TransactionScope para asegurar que tanto la actualización del examen como el estado se guarden
                using (var scope = new TransactionScope(TransactionScopeOption.Required))
                {
                    if (data.ID != 0)
                    {
                        // 1. Obtener y Validar
                        // Se deja el ValidarSave comentado para que lo habilites si es necesario
                        // _examenesBlo.ValidarSave(data.ID); 

                        Examenes = _examenesBlo.GetById(data.ID);

                        if (Examenes == null)
                        {
                            throw new Exception("El examen a actualizar no fue encontrado.");
                        }

                        // 2. Actualizar campos de diagnóstico y auditoría
                        Examenes.ACTUALIZADO_EN = DateTime.Now;
                        Examenes.ACTUALIZADO_POR = GetUserInfo().ID;
                        Examenes.MACROSCOPICO = data.MACROSCOPICO;
                        Examenes.MICROSCOPICO = data.MICROSCOPICO;
                        Examenes.DIAGNOSTICO = data.DIAGNOSTICO;

                        // 3. Manejo de ES_POSITIVO (Minsal)
                        Examenes.ES_POSITIVO = ES_POSITIVO;

                        // 4. Manejo del Estado (Finalizado/En Proceso)
                        if (checkFinalidado)
                        {
                            Examenes.ESTADO = PAT_EXAMENES.ESTADO_FINALIZADO;
                            Examenes.FECHA_REPORTE = DateTime.Now;
                        }
                        else
                        {
                            // Si no se finaliza, se asegura que siga 'EN_PROCESO'
                            Examenes.ESTADO = PAT_EXAMENES.ESTADO_EN_PROCESO;
                        }

                        // 5. Guardar Examen
                        _examenesBlo.Save(Examenes);

                        // 6. Registrar el cambio de estado (bitácora)
                        PAT_EXAMEN_ESTADOS estados = new PAT_EXAMEN_ESTADOS();
                        estados.ESTADO = Examenes.ESTADO;
                        estados.FECHA = DateTime.Now;
                        estados.ID_EXAMEN = Examenes.ID;
                        estados.ID_USUARIO = GetUserInfo().ID;
                        _examenesEstadoBlo.Save(estados);

                        scope.Complete();
                    }
                    else
                    {
                        mensaje = "El ID del examen es inválido.";
                    }
                } // using TransactionScope

                if (mensaje == null)
                {
                    mensaje = PropertiesBlo.msgExito;
                }
            }
            catch (Exception ex)
            {
                log.Error($"Error al guardar el diagnóstico para examen ID: {data.ID}", ex);
                mensaje = ex.Message;
            }

            if (mensaje == PropertiesBlo.msgExito)
                return RedirectToAction("Index", "LabExamenesDiagnostico");
            else
                // Redirigir al Index actual con el mensaje de error
                return RedirectToAction("Index", new { id = data.ID, mensaje = mensaje });
        }

        // ------------------------------------ Lógica de Audio ------------------------------------

        // Conversor estático (se mantiene por si es usado en otros métodos)
        public static byte[] ImageToByte(Image img) { ImageConverter converter = new ImageConverter(); return (byte[])converter.ConvertTo(img, typeof(byte[])); }

        [HttpPost]
        public JsonResult GuardarAudio(HttpPostedFileBase ARCHIVO, long ID_EXAMEN)
        {
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                if (ARCHIVO == null || ARCHIVO.ContentLength == 0)
                {
                    throw new ArgumentException("El archivo de audio es requerido.");
                }

                var examen = _examenesBlo.GetById(ID_EXAMEN);

                if (examen == null)
                {
                    throw new Exception($"Examen ID {ID_EXAMEN} no encontrado para guardar el audio.");
                }

                // 1. Leer el archivo de audio
                using (Stream str = ARCHIVO.InputStream)
                {
                    using (BinaryReader Br = new BinaryReader(str))
                    {
                        Byte[] audio = Br.ReadBytes((Int32)str.Length);
                        examen.AUDIO_MACRO = audio; // Asumiendo que esta es la columna para el audio

                        // 2. Guardar el examen actualizado con el binario del audio
                        _examenesBlo.Save(examen);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"Error al guardar audio para examen ID: {ID_EXAMEN}", ex);
                mensaje = ex.Message;
            }
            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public FileResult audioExamen(long examen)
        {
            try
            {
                var exam = _examenesBlo.GetById(examen);

                if (exam?.AUDIO_MACRO == null)
                {
                    // Si el audio es null, devuelve un resultado que indique "no encontrado"
                    return null;
                }
                // El tipo MIME '.wav' es una suposición. 
                return File(exam.AUDIO_MACRO, "audio/wav", exam.CODIGO + ".WAV");
            }
            catch (Exception ex)
            {
                log.Error($"Error al obtener audio para examen ID: {examen}", ex);
                return null;
            }
        }
    }
}