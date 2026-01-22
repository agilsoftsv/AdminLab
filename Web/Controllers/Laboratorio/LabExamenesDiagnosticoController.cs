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
using Microsoft.Reporting.WebForms;
using Dao;
using Web.Modelos.Reportes;
using Web.Helpers; 

namespace View.Controllers.Laboratorio
{
    [NoCache]
    [Autorizacion]
    public class LabExamenesDiagnosticoController : BaseController
    {
        /// <summary>
        /// instancia de la interfas para poder hacer el CRUD
        /// </summary>
        /// <returns></returns>
        [Inject]
        public IExamenesBlo _examenesBlo { get; set; }
        [Inject]
        public IExamenEstadosBlo _examenesEstadoBlo { get; set; }

        //[Inject]
        //public ITipoExamenBlo _tipoExamenBlo { get; set; }
        [Inject]
        public ITipoMuestraBlo _tipoMuestraBlo { get; set; }

        [HttpGet]
        public ActionResult Index()
        {
            List<string> estados = new List<string>();
            estados.Add(PAT_EXAMENES.ESTADO_TODO);
            estados.Add(PAT_EXAMENES.ESTADO_NUEVO);
            estados.Add(PAT_EXAMENES.ESTADO_EN_PROCESO);
            estados.Add(PAT_EXAMENES.ESTADO_FINALIZADO);


                    
            ViewBag.tipoMuestras = _tipoMuestraBlo.GetAll();

            ViewBag.estados = estados;

            return View();
        }

        /// <summary>
        /// Metodo para  llenar el grid 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetExamenes(int? page, int? limit, string sortBy, string direction, string idEstados,long idTipoMuestras, string searchString = null)
        {
            try
            {
                int total = 0;
                var records = _examenesBlo.GetExamenes(out total, page, limit, sortBy, direction, idEstados, idTipoMuestras, GetUserInfo(), searchString);

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }

        [HttpGet]
        public void Reporte(long id)
        {
            List<ReportParameter> parameters = new List<ReportParameter>();

            try
            {
                string baseUrl = string.Format("{0}://{1}{2}",
                Request.Url.Scheme,
                Request.Url.Authority,
                Url.Content("~"));

                // El cuarto parámetro (is-nullable) es 'false' por defecto
                parameters.Add(new ReportParameter("RUTA_BASE", baseUrl, false));

                // 1. OBTENCIÓN DE DATOS PRINCIPALES Y PROYECCIÓN COMPLETA
                var resultadoExamenLista = _SQLBDEntities.VIEW_RESULTADO_EXAMEN.AsNoTracking()
                    .Where(w => w.ID_EXAMEN == id)
                    .ToList();

                var resultadoExamenModificado = resultadoExamenLista.Select(r => new ReporteResultadoExamenDTO
                {
                    // ======================================================================
                    // MAPEO COMPLETO (SOLO COLUMNAS EXISTENTES EN VIEW_RESULTADO_EXAMEN)
                    // ======================================================================
                    ID_EXAMEN = r.ID_EXAMEN,
                    TIPO_EXAMEN = r.TIPO_EXAMEN,
                    CODIGO = r.CODIGO != null ? r.CODIGO : string.Empty,
                    // Asumiendo que CODIGO_BARRA es byte[] y se convierte a Base64 string
                    CODIGO_BARRA = r.CODIGO_BARRA != null ? Convert.ToBase64String(r.CODIGO_BARRA) : string.Empty,

                    ID_HOSPITAL = r.ID_HOSPITAL,
                    HOSPITAL = r.HOSPITAL,
                    ID_TIPO_MUESTRA = r.ID_TIPO_MUESTRA,
                    MUESTRA = r.MUESTRA,
                    ID_PACIENTE = r.ID_PACIENTE,
                    PACIENTE = r.PACIENTE,
                    SEXO = r.SEXO,

                    EDAD = r.EDAD,
                    ID_CLIENTE = r.ID_CLIENTE,
                    MEDICO = r.MEDICO,
                    ID_ASEGURADORA = r.ID_ASEGURADORA,
                    ASEGURADORA = r.ASEGURADORA,

                    DIAGNOSTICO = r.DIAGNOSTICO != null
                        ? r.DIAGNOSTICO.Replace("&", "&amp;")
                        : string.Empty,
                    MACROSCOPICO = r.MACROSCOPICO != null
                        ? r.MACROSCOPICO.Replace("&", "&amp;")
                        : string.Empty,
                    MICROSCOPICO = r.MICROSCOPICO != null
                        ? r.MICROSCOPICO.Replace("&", "&amp;")
                        : string.Empty,

                    ESTADO = r.ESTADO,

                    FECHA_REPORTE = r.FECHA_REPORTE,
                    FECHA_RECIBIDA = r.FECHA_RECIBIDA,

                    // Campos que requieren conversión si vienen de la BD como tipo TEXT/NTEXT
                    MACRO = r.MACRO.ToString(),   // bool a string
                    MICRO = r.MICRO.ToString(),   // bool a string
                    DIAG = r.DIAG.ToString(),     // bool a string
                    FIRMA = r.FIRMA, // Mantenemos FIRMA, que es binario
                    PATOLOGO = r.PATOLOGO,
                    EXPEDIENTE = r.EXPEDIENTE,

                    // ======================================================================
                    // CAMPOS JUSTIFICADOS (QUITANDO TAGS HTML para AISLAR)
                    // ======================================================================
                    DIAGNOSTICO_JUSTIFICADO = r.DIAGNOSTICO ?? string.Empty,
                    MACROSCOPICO_JUSTIFICADO = r.MACROSCOPICO ?? string.Empty,
                    MICROSCOPICO_JUSTIFICADO = r.MICROSCOPICO ?? string.Empty,
                }).ToList();


                // 2. REESTABLECER: OBTENCIÓN Y PIVOTEO DE IMÁGENES

                // a. Obtener listas de la BD (una fila por imagen)
                var listaDiag = _SQLBDEntities.VIEW_IMAGEN_DIAGNOSTICO_EXAMEN.AsNoTracking()
                               .Where(w => w.ID_EXAMEN == id).AsQueryable();

                var listaMacro = _SQLBDEntities.VIEW_IMAGEN_MACROSCOPICO_EXAMEN.AsNoTracking()
                                               .Where(w => w.ID_EXAMEN == id).AsQueryable();

                var listaMicro = _SQLBDEntities.VIEW_IMAGEN_MICROSCOPICO_EXAMEN.AsNoTracking()
                                               .Where(w => w.ID_EXAMEN == id).AsQueryable();

                // b. Pivotear las listas usando el método GetListaImagenes
                // Esta llamada convierte el dataset de N filas x 1 imagen a N/3 filas x 3 imágenes
                var listaDiagPivotada = GetListaImagenes(listaDiag);
                var listaMacroPivotada = GetListaImagenes(listaMacro);
                var listaMicroPivotada = GetListaImagenes(listaMicro);


                // 3. Cargar el reporte
                LoadReport("ResultadoEstudio",
                            "PDF",
                            true,
                            parameters,
                            resultadoExamenModificado ?? new List<ReporteResultadoExamenDTO>(),
                            "ResultadoExamen",
                            listaDiagPivotada,
                            "ImagenDiag",
                            listaMacroPivotada,
                            "ImagenMacro",
                            listaMicroPivotada,
                            "ImagenMicro");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                // La línea 190 es la línea LoadReport (o la anterior de proyección si hubo error en LINQ)
                throw new Exception("Error al generar el reporte: " + ex.Message, ex);
            }
        }

        //[HttpGet]
        //public void Reporte(long id)
        //{
        //    List<ReportParameter> parameters = new List<ReportParameter>();
        //    Dictionary<string, string> parametersData = new Dictionary<string, string>();

        //    try
        //    {
        //        // 1. OBTENER Y EJECUTAR LAS CONSULTAS DE IMÁGENES
        //        // Se usa .ToList() para que GetListaImagenes reciba una colección en memoria (IEnumerable<T>).
        //        var listaDiag = _SQLBDEntities.VIEW_IMAGEN_DIAGNOSTICO_EXAMEN.AsNoTracking()
        //                                      .Where(w => w.ID_EXAMEN == id).ToList();

        //        var listaMacro = _SQLBDEntities.VIEW_IMAGEN_MACROSCOPICO_EXAMEN.AsNoTracking()
        //                                       .Where(w => w.ID_EXAMEN == id).ToList();

        //        var listaMicro = _SQLBDEntities.VIEW_IMAGEN_MICROSCOPICO_EXAMEN.AsNoTracking()
        //                                       .Where(w => w.ID_EXAMEN == id).ToList();


        //        // 2. OBTENER DATOS PRINCIPALES Y LLEVARLOS A MEMORIA
        //        // El .ToList() aquí es CRÍTICO para evitar el error original de LINQ to Entities.
        //        var resultadoExamenLista = _SQLBDEntities.VIEW_RESULTADO_EXAMEN.AsNoTracking()
        //                                                 .Where(w => w.ID_EXAMEN == id)
        //                                                 .ToList();

        //        // 3. PROYECCIÓN EXPLÍCITA (SOLUCIÓN AL ARGUMENTEXCEPTION)
        //        // Se mapea cada campo individualmente para evitar cualquier omisión o error de casing.
        //        var resultadoExamenModificado = resultadoExamenLista.Select(r => new
        //        {
        //            // Mapeo explícito de campos originales (DEBEN COINCIDIR EXACTAMENTE EN NOMBRE Y CASING)
        //            ID_EXAMEN = r.ID_EXAMEN,
        //            TIPO_EXAMEN = r.TIPO_EXAMEN,
        //            CODIGO = r.CODIGO,
        //            CODIGO_BARRA = r.CODIGO_BARRA,
        //            ID_HOSPITAL = r.ID_HOSPITAL,
        //            HOSPITAL = r.HOSPITAL,
        //            ID_TIPO_MUESTRA = r.ID_TIPO_MUESTRA,
        //            MUESTRA = r.MUESTRA,
        //            ID_PACIENTE = r.ID_PACIENTE,
        //            PACIENTE = r.PACIENTE,
        //            SEXO = r.SEXO,
        //            EDAD = r.EDAD,
        //            ID_CLIENTE = r.ID_CLIENTE,
        //            MEDICO = r.MEDICO,
        //            ID_ASEGURADORA = r.ID_ASEGURADORA,
        //            ASEGURADORA = r.ASEGURADORA,
        //            DIAGNOSTICO = r.DIAGNOSTICO, // Campo original
        //            MACROSCOPICO = r.MACROSCOPICO, // Campo original
        //            MICROSCOPICO = r.MICROSCOPICO, // Campo original
        //            ESTADO = r.ESTADO,
        //            FECHA_REPORTE = r.FECHA_REPORTE,
        //            FECHA_RECIBIDA = r.FECHA_RECIBIDA,
        //            MACRO = r.MACRO,
        //            MICRO = r.MICRO,
        //            DIAG = r.DIAG,
        //            FIRMA = r.FIRMA,
        //            PATOLOGO = r.PATOLOGO,
        //            EXPEDIENTE = r.EXPEDIENTE,
        //            // (Asegúrate que cualquier otro campo original que use el RDLC esté AQUÍ)

        //            // CAMPOS NUEVOS CON FORMATO HTML (Debe coincidir el casing con el RDLC)
        //            DIAGNOSTICO_JUSTIFICADO = r.DIAGNOSTICO != null
        //                                      ? $"<div style=\"text-align: justify;\">{r.DIAGNOSTICO}</div>"
        //                                      : string.Empty,

        //            MACROSCOPICO_JUSTIFICADO = r.MACROSCOPICO != null
        //                                       ? $"<div style=\"text-align: justify;\">{r.MACROSCOPICO}</div>"
        //                                       : string.Empty,

        //            MICROSCOPICO_JUSTIFICADO = r.MICROSCOPICO != null
        //                                       ? $"<div style=\"text-align: justify;\">{r.MICROSCOPICO}</div>"
        //                                       : string.Empty,
        //        }).ToList();


        //        // 4. Cargar el reporte
        //        LoadReport("rptResultadoExamen",
        //                    "PDF",
        //                    true,
        //                    parameters,
        //                    resultadoExamenModificado,
        //                    "ResultadoExamen",
        //                    GetListaImagenes(listaDiag),
        //                    "ImagenDiag",
        //                    GetListaImagenes(listaMacro),
        //                    "ImagenMacro",
        //                    GetListaImagenes(listaMicro),
        //                    "ImagenMicro");
        //    }
        //    catch (Exception ex)
        //    {
        //        // La línea 177 (o similar) es donde atrapamos el error del ReportViewer.
        //        log.Error(ex);
        //        throw new HttpException(404, null);
        //    }
        //}

        //[HttpGet]
        //public void Reporte(long id)
        //{
        //    List<ReportParameter> parameters = new List<ReportParameter>();
        //    Dictionary<string, string> parametersData = new Dictionary<string, string>();

        //    try
        //    {
        //        var listaDiag = _SQLBDEntities.VIEW_IMAGEN_DIAGNOSTICO_EXAMEN.AsNoTracking()
        //                        .Where(w => w.ID_EXAMEN == id).AsQueryable();

        //        var listaMacro = _SQLBDEntities.VIEW_IMAGEN_MACROSCOPICO_EXAMEN.AsNoTracking()
        //                        .Where(w => w.ID_EXAMEN == id).AsQueryable();

        //        var listaMicro = _SQLBDEntities.VIEW_IMAGEN_MICROSCOPICO_EXAMEN.AsNoTracking()
        //                        .Where(w => w.ID_EXAMEN == id).AsQueryable();


        //        LoadReport("rptResultadoExamen",
        //                    "PDF",
        //                    true,
        //                    parameters,
        //                   _SQLBDEntities.VIEW_RESULTADO_EXAMEN.AsNoTracking()
        //                   .Where(w => w.ID_EXAMEN == id).ToList(),
        //                    "ResultadoExamen",
        //                    GetListaImagenes(listaDiag),
        //                    "ImagenDiag",
        //                    GetListaImagenes(listaMacro),
        //                    "ImagenMacro",
        //                    GetListaImagenes(listaMicro),
        //                    "ImagenMicro");
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //        throw new HttpException(404, null);
        //    }
        //}

        //public List<VIEW_IMAGENES_EXAMEN> GetListaImagenes<T>(IQueryable<T> lista)
        //{
        //    List<VIEW_IMAGENES_EXAMEN> resultados = new List<VIEW_IMAGENES_EXAMEN>();
        //    int pagina = 1, limite = 3, contador = 1;

        //    if (lista != null)
        //        for (int i = 1; i <= Math.Ceiling(Convert.ToDecimal(lista.Count()) / Convert.ToDecimal(3.00)); i++)
        //        {
        //            VIEW_IMAGENES_EXAMEN imagenes = new VIEW_IMAGENES_EXAMEN();
        //            int start = (pagina - 1) * limite;
        //            contador = 1;
        //            foreach (var item in lista.OrdenarGrid("ID", "asc").Skip(start).Take(limite))
        //            {
        //                byte[] foto = (byte[])item.GetType().GetProperty("FOTO").GetValue(item, null);
        //                string nombre = (string)item.GetType().GetProperty("FOTO_NOMBRE").GetValue(item, null);
        //                if (contador == 1)
        //                {
        //                    imagenes.FOTO_NOMBRE1 = nombre;
        //                    imagenes.FOTO1 = foto;
        //                }
        //                else if (contador == 2)
        //                {
        //                    imagenes.FOTO_NOMBRE2 = nombre;
        //                    imagenes.FOTO2 = foto;
        //                }
        //                else if (contador == 3)
        //                {
        //                    imagenes.FOTO_NOMBRE3 = nombre;
        //                    imagenes.FOTO3 = foto;
        //                }
        //                contador++;
        //            }
        //            resultados.Add(imagenes);
        //            pagina++;
        //        }

        //    return resultados;
        //}

        public List<VIEW_IMAGENES_EXAMEN> GetListaImagenes<T>(IQueryable<T> lista)
        {
            List<VIEW_IMAGENES_EXAMEN> resultados = new List<VIEW_IMAGENES_EXAMEN>();
            int pagina = 1, limite = 3, contador = 1;

            if (lista != null)
                // Calcula el número de filas de 3 imágenes que se deben generar
                for (int i = 1; i <= Math.Ceiling(Convert.ToDecimal(lista.Count()) / Convert.ToDecimal(3.00)); i++)
                {
                    VIEW_IMAGENES_EXAMEN imagenes = new VIEW_IMAGENES_EXAMEN();
                    int start = (pagina - 1) * limite;
                    contador = 1;

                    // Itera sobre el bloque de 3 imágenes (o menos si es la última fila)
                    foreach (var item in lista.OrdenarGrid("ID", "asc").Skip(start).Take(limite))
                    {
                        // CRÍTICO: Leemos 'FOTO' (byte[]) y 'FOTO_NOMBRE' (string) de la vista SQL
                        byte[] fotoBytes = (byte[])item.GetType().GetProperty("FOTO").GetValue(item, null);
                        string nombre = (string)item.GetType().GetProperty("FOTO_NOMBRE").GetValue(item, null);

                        // Convertimos el byte[] a string Base64 (que es lo que espera tu DTO)
                        string base64 = fotoBytes != null && fotoBytes.Length > 0 ? Convert.ToBase64String(fotoBytes) : null;

                        if (contador == 1)
                        {
                            imagenes.FOTO_NOMBRE1 = nombre;
                            imagenes.FOTO1 = base64; // Asigna string Base64 a string FOTO1
                        }
                        else if (contador == 2)
                        {
                            imagenes.FOTO_NOMBRE2 = nombre;
                            imagenes.FOTO2 = base64; // Asigna string Base64 a string FOTO2
                        }
                        else if (contador == 3)
                        {
                            imagenes.FOTO_NOMBRE3 = nombre;
                            imagenes.FOTO3 = base64; // Asigna string Base64 a string FOTO3
                        }
                        contador++;
                    }
                    resultados.Add(imagenes);
                    pagina++;
                }

            return resultados;
        }



    }
}
