using Blo.Seguridad;
using Microsoft.Reporting.WebForms;
using Model;
using Ninject;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Web.Controllers {
    public class BaseController : Controller {



        /// <summary>
        /// Permite el seguimiento de errores
        /// </summary>
        public static readonly log4net.ILog log =
                log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Propiedad que representa el objeto principal de acceso a logica del 
        /// negocio para la entidad IParametroBlo.
        /// </summary>
        [Inject]
        public IParametroBlo _parametrosSegBlo { get; set; }

        /// <summary>
        /// Propiedad que representa el objeto principal de acceso a datos
        /// por medio de esta se prodra acceder a las funciones, procedimientos
        /// almecenados y vistas SQL
        /// </summary>
        public SQLDBEntities _SQLBDEntities = new SQLDBEntities();

        /// <summary>
        /// Propiedad que permite asignar un valor por default de un select
        /// </summary>
        public string _VALORDEFAULT = "";


        /// <summary>
        /// Metodo que permite obtener un parametro por su codigo
        /// </summary>
        /// <param name="codigo"></param>
        /// <returns> valor del parametro</returns>
        public string ObtenerParametro(string codigo)
        {
            string valor = null;
            try
            {
                valor = _parametrosSegBlo.GetParametroByCodigo(codigo).VALOR;
            }
            catch (Exception ex)
            {
                ErrorMensaje(ex.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name);
                throw new System.ArgumentException("Error intentando obtener un parametro de Base de Datos");
            }
            return valor;
        }

        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        public void ErrorMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null)
        {
           _parametrosSegBlo.ErrorMensaje(mensaje, claseOrigen, metodo, ex);
        }

        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        public void InfoMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null)
        {
            _parametrosSegBlo.InfoMensaje(mensaje, claseOrigen, metodo, ex);
        }

        /// <summary>
        /// Metodo usado para enviar mensajes a la vista solo para casos de usar los controles DevExpress (GridView)
        /// </summary>
        /// <param name="message">ViewBag generico que contiene el mensaje</param>
        protected void SetErrorText(string message)
        {
            ViewBag.GeneralError = message;
        }

        /// <summary>
        /// Indica si el usuario esta logeado
        /// </summary>
        /// <returns>True o false</returns>
        public bool IsAuthenticated()
        {
            return GetUserInfo() != null;
        }

        /// <summary>
        /// Retorna la información del usuario logeado
        /// </summary>
        /// <returns>Objeto SEG_ROL_USUARIO</returns>
        public SEG_ROL_USUARIO GetUserInfo()
        {
            return Session["User"] as SEG_ROL_USUARIO;
        }

        /// <summary>
        /// Permite encriptar un string usando el algoritmo Sha1
        /// </summary>
        /// <param name="text">String a encriptar</param>
        /// <returns>Texto encriptado</returns>
        public static string GetSHA(String texto)
        {
            SHA512 sha = SHA512CryptoServiceProvider.Create();
            Byte[] textOriginal = ASCIIEncoding.Default.GetBytes(texto);
            Byte[] hash = sha.ComputeHash(textOriginal);
            StringBuilder cadena = new StringBuilder();
            foreach (byte i in hash)
                cadena.AppendFormat("{0:x2}", i);

            return cadena.ToString().ToUpper();
        }


        public void ToResponse(byte[] documentData, string format, bool isInline, string fileName)
        {
            //string contentType;
            //string disposition = (isInline) ? "inline" : "attachment";

            //switch (format.ToLower())
            //{
            //    case "xls":
            //        contentType = "application/vnd.ms-excel";
            //        break;
            //    case "xlsx":
            //        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //        break;
            //    case "mht":
            //        contentType = "message/rfc822";
            //        break;
            //    case "html":
            //        contentType = "text/html";
            //        break;
            //    case "txt":
            //    case "csv":
            //        contentType = "text/plain";
            //        break;
            //    case "png":
            //        contentType = "image/png";
            //        break;
            //    default:
            //        contentType = String.Format("application/{0}", format);
            //        break;
            //}

            //Response.ContentType = contentType;
            //Response.AddHeader("application/x-www-form-urlencoded", String.Format("{0}; filename={1}", disposition, fileName));

            if (format.ToLower() == "pdf")
            {
                Response.Clear();
              
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline;filename=" + fileName + ".pdf");
                Response.Buffer = true;
                Response.BinaryWrite(documentData);
                Response.End();
            }
            else
            {
                Response.Clear();
                Response.ContentType = "text/html";
                Response.Charset = "utf-8";
                Response.BinaryWrite(documentData);
                Response.End();
            }
        }

        /// <summary>
        /// Metodo que permite convertir un numero en letras
        /// </summary>
        /// <param name="hora">valor numerico</param>
        /// <returns>string con la cantidad en letras</returns>
        public static string HorasToLetras(int hora)
        {
            string Num2Text = "";

            if (hora == 0) Num2Text = "cero";
            else if (hora == 1) Num2Text = "uno";
            else if (hora == 2) Num2Text = "dos";
            else if (hora == 3) Num2Text = "tres";
            else if (hora == 4) Num2Text = "cuatro";
            else if (hora == 5) Num2Text = "cinco";
            else if (hora == 6) Num2Text = "seis";
            else if (hora == 7) Num2Text = "siete";
            else if (hora == 8) Num2Text = "ocho";
            else if (hora == 9) Num2Text = "nueve";
            else if (hora == 10) Num2Text = "diez";
            else if (hora == 11) Num2Text = "once";
            else if (hora == 12) Num2Text = "doce";
            else if (hora == 13) Num2Text = "trece";
            else if (hora == 14) Num2Text = "catorce";
            else if (hora == 15) Num2Text = "quince";
            else if (hora == 16) Num2Text = "dieciséis";
            else if (hora == 17) Num2Text = "diecisiete";
            else if (hora == 18) Num2Text = "dieciocho";
            else if (hora == 19) Num2Text = "diecinueve";
            else if (hora == 20) Num2Text = "veinte";
            else if (hora == 21) Num2Text = "veintiún";
            else if (hora == 22) Num2Text = "veintidós";
            else if (hora == 23) Num2Text = "Veintitrés";

            return "a las " + Num2Text +" horas del día ";
        }


        /// <summary>
        /// Metodo que permite convertir un numero en letras
        /// </summary>
        /// <param name="value">valor numerico</param>
        /// <returns>string con la cantidad en letras</returns>
        public string NumberToText(decimal value)
        {
            string Num2Text = "";
            decimal decimales = value;

            value = Math.Truncate(value);
            if (value == 0) Num2Text = "CERO";
            else if (value == 1) Num2Text = "UNO";
            else if (value == 2) Num2Text = "DOS";
            else if (value == 3) Num2Text = "TRES";
            else if (value == 4) Num2Text = "CUATRO";
            else if (value == 5) Num2Text = "CINCO";
            else if (value == 6) Num2Text = "SEIS";
            else if (value == 7) Num2Text = "SIETE";
            else if (value == 8) Num2Text = "OCHO";
            else if (value == 9) Num2Text = "NUEVE";
            else if (value == 10) Num2Text = "DIEZ";
            else if (value == 11) Num2Text = "ONCE";
            else if (value == 12) Num2Text = "DOCE";
            else if (value == 13) Num2Text = "TRECE";
            else if (value == 14) Num2Text = "CATORCE";
            else if (value == 15) Num2Text = "QUINCE";
            else if (value < 20) Num2Text = "DIECI" + NumberToText(value - 10);
            else if (value == 20) Num2Text = "VEINTE";
            else if (value < 30) Num2Text = "VEINTI" + NumberToText(value - 20);
            else if (value == 30) Num2Text = "TREINTA";
            else if (value == 40) Num2Text = "CUARENTA";
            else if (value == 50) Num2Text = "CINCUENTA";
            else if (value == 60) Num2Text = "SESENTA";
            else if (value == 70) Num2Text = "SETENTA";
            else if (value == 80) Num2Text = "OCHENTA";
            else if (value == 90) Num2Text = "NOVENTA";
            else if (value < 100) Num2Text = NumberToText(Math.Truncate(value / 10) * 10) + " Y " + NumberToText(value % 10);
            else if (value == 100) Num2Text = "CIEN";
            else if (value < 200) Num2Text = "CIENTO " + NumberToText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = NumberToText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) Num2Text = "QUINIENTOS";
            else if (value == 700) Num2Text = "SETECIENTOS";
            else if (value == 900) Num2Text = "NOVECIENTOS";
            else if (value < 1000) Num2Text = NumberToText(Math.Truncate(value / 100) * 100) + " " + NumberToText(value % 100);
            else if (value == 1000) Num2Text = "MIL";
            else if (value < 2000) Num2Text = "MIL " + NumberToText(value % 1000);
            else if (value < 1000000)
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) Num2Text = Num2Text + " " + NumberToText(value % 1000);
            }

            else if (value == 1000000) Num2Text = "UN MILLON";
            else if (value < 2000000) Num2Text = "UN MILLON " + NumberToText(value % 1000000);
            else if (value < 1000000000000)
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + NumberToText(value - Math.Truncate(value / 1000000) * 1000000);
            }

            else if (value == 1000000000000) Num2Text = "UN BILLON";
            else if (value < 2000000000000) Num2Text = "UN BILLON " + NumberToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

            else
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + NumberToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }

            return Num2Text;
        }

        /// <summary>
        /// VER FOTO DE PERFIL
        /// </summary>
        /// <returns></returns>       
        public void VerFoto()
        {
            try
            {
                SEG_ROL_USUARIO foto = (SEG_ROL_USUARIO)Session["User"];

                Response.Clear();

                if (foto.FOTO_TIPO.ToLower() == ".png")
                    Response.ContentType = "image/png";
                else if (foto.FOTO_TIPO.ToLower() == ".gif")
                    Response.ContentType = "image/gif";
                else
                    Response.ContentType = "image/jpg";

                Response.AddHeader("content-disposition", "inline;filename=" + foto.USUARIO);
                Response.Buffer = true;
                Response.BinaryWrite(foto.FOTO);
                Response.End();
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        /// <summary>
        /// VER FIRMA DE USUARIO
        /// </summary>
        /// <returns></returns>       
        public void VerFirma()
        {
            try
            {
                SEG_ROL_USUARIO firma = (SEG_ROL_USUARIO)Session["User"];

                Response.Clear();

                if (firma.FIRMA_TIPO.ToLower() == ".png")
                    Response.ContentType = "image/png";
                else if (firma.FIRMA_TIPO.ToLower() == ".gif")
                    Response.ContentType = "image/gif";
                else
                    Response.ContentType = "image/jpg";

                Response.AddHeader("content-disposition", "inline;filename=" + firma.USUARIO);
                Response.Buffer = true;
                Response.BinaryWrite(firma.FIRMA);
                Response.End();
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        /// <summary>
        /// Permite descargar un reporte en diferentes formatos como PDF, Word y Excel
        /// </summary>
        /// <param name="nombre">Nombre del reporte</param>
        /// <param name="formato">Define si es PDF, Word ó Excel</param>
        /// <param name="codEmpresa">Define para que empresa se genera, ademas de obtener la información de esta</param>
        /// <param name="parametros">Lista de parametros</param>
        /// <param name="query">Consulta</param>
        /// <param name="nombreDataSet">Nombre del Dataset usado en el Reporte</param>
        /// <param name="query2">Consulta 2 es opcional</param>
        /// <param name="nombreDataSet2">Es requerido solo si define Consulta 2</param>
        /// <param name="query3">Consulta 3 es opcional</param>
        /// <param name="nombreDataSet3">Es requerido solo si define Consulta 3</param>
        /// <param name="query4">Consulta 4 es opcional</param>
        /// <param name="nombreDataSet4">Es requerido solo si define Consulta 4</param>
        /// <param name="query5">Consulta 5 es opcional</param>
        /// <param name="nombreDataSet5">Es requerido solo si define Consulta 5</param>
        public void LoadReport(String nombre, string formato,bool conImagenes, List<ReportParameter> parametros,
        IEnumerable<dynamic> query, String nombreDataSet,
        IEnumerable<dynamic> query2 = null, String nombreDataSet2 = null,
        IEnumerable<dynamic> query3 = null, String nombreDataSet3 = null,
        IEnumerable<dynamic> query4 = null, String nombreDataSet4 = null,
        IEnumerable<dynamic> query5 = null, String nombreDataSet5 = null)
        {
            try
            {
                ReportViewer reportViewer = new ReportViewer();

                reportViewer.SizeToReportContent = true;
                reportViewer.ZoomMode = ZoomMode.Percent;
                reportViewer.ZoomPercent = 90;
                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.LocalReport.EnableExternalImages = true;
                reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"Reportes\" + nombre + ".rdlc";
                //reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet, query));

                if (query == null)
                {
                    // Lanzamos una excepción más específica para NullReference.
                    // Esto atrapará errores si el controlador llama con un 'query' nulo.
                    throw new ArgumentNullException(nameof(query), "El DataSet principal ('query') no puede ser nulo al cargar el reporte.");
                }

                reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet, query));

                if (query2 != null && nombreDataSet2 != null)
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet2, query2));
                if (query3 != null && nombreDataSet3 != null)
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet3, query3));
                if (query4 != null && nombreDataSet4 != null)
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet4, query4));
                if (query5 != null && nombreDataSet5 != null)
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource(nombreDataSet5, query5));


                if (conImagenes)
                {
                    List<SEG_RPT_IMAGENES> rptImagenes = new List<SEG_RPT_IMAGENES>();
                    SEG_RPT_IMAGENES rptImagen = new SEG_RPT_IMAGENES();
                    //rptImagen.NOTA = "*El laboratorio se hace responsable del material por 3 meses";
                    rptImagen.NOTA = "";
                    rptImagen.IMG_ENCABEZADO1 = @"File:\" + Server.MapPath("/") + "Content/Images/rptEncabezado1.jpg";
                    rptImagen.IMG_ENCABEZADO2 = @"File:\" + Server.MapPath("/") + "Content/Images/rptEncabezado2.jpg";
                    rptImagen.IMG_ENCABEZADO3 = @"File:\" + Server.MapPath("/") + "Content/Images/rptEncabezado3.jpg";
                    rptImagen.IMG_FIRMA_LAB = @"File:\" + Server.MapPath("/") + "Content/Images/sello_laboratorio.jpg";
                    rptImagen.IMG_FONDO = @"File:\" + Server.MapPath("/") + "Content/Images/rptFondo.jpg";

                 //   rptImagen.IMG_FIRMA = @"File:\" + Server.MapPath("/") + "Content/Images/rptFirma.png";

                    rptImagen.IMG_PIE = @"File:\" + Server.MapPath("/") + "Content/Images/rptPie.jpg";
                    rptImagenes.Add(rptImagen);
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource("RPT_IMAGENES", rptImagenes));
                }


                //Agregando parametros al reporte
                foreach (var param in parametros) reportViewer.LocalReport.SetParameters(param);


                //Permite la descarga del reporte en diferentes formatos
                switch (formato.ToUpper())
                {
                    case "PDF":
                        ImprimirPDF(reportViewer, nombre);
                        break;
                    case "WORD":
                        ImprimirWord(reportViewer, nombre);
                        break;
                    case "EXCEL":
                        ImprimirExcel(reportViewer, nombre);
                        break;
                }


            }
            catch (Exception ex)
            {

                log.Error(ex);
                throw;

                // throw new System.ArgumentException("Error al cargar el Reporte: " + nombre);
            }
        }


        /// <summary>
        /// Metodo que permite descargar el reporte en formato PDF
        /// </summary>
        /// <param name="reporte">Objeto que contiene la definición del reporte</param>
        /// <param name="nombre">Nombre con el que se descarga el reporte</param>
        public void ImprimirPDF(ReportViewer reporte, string nombre)
        {
            try
            {
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "inline;filename=" + nombre + ".pdf");
                Response.Buffer = true;
                Response.BinaryWrite(reporte.LocalReport.Render("PDF", null));
                Response.End();
            }
            catch (Exception ex)
            {
                throw;
                //log.Error(ex);
                //throw new System.ArgumentException("Error al imprimir en PDF el Reporte: " + nombre);
            }
        }


        /// <summary>
        /// Metodo que permite descargar el reporte en formato Word
        /// </summary>
        /// <param name="reporte">Objeto que contiene la definición del reporte</param>
        /// <param name="nombre">Nombre con el que se descarga el reporte</param>
        public void ImprimirWord(ReportViewer reporte, string nombre)
        {
            try
            {
                Response.Clear();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("content-disposition", "attachment; filename=" + nombre + ".doc");
                Response.Buffer = true;
                Response.BinaryWrite(reporte.LocalReport.Render("WORD", null));
                Response.End();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al imprimir en WORD el Reporte: " + nombre);
            }
        }


        /// <summary>
        /// Metodo que permite descargar el reporte en formato Excel
        /// </summary>
        /// <param name="reporte">Objeto que contiene la definición del reporte</param>
        /// <param name="nombre">Nombre con el que se descarga el reporte</param>
        public void ImprimirExcel(ReportViewer reporte, string nombre)
        {
            try
            {
                //Response.Clear();
                //Response.ContentType = "application/xls";
                //Response.AddHeader("content-disposition", "attachment; filename=" + nombre + ".xls");
                //Response.Buffer = true;
                //Response.BinaryWrite(reporte.LocalReport.Render("EXCEL", null));
                //Response.End();

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=" + nombre + ".xlsx");
                Response.Buffer = true;
                Response.BinaryWrite(reporte.LocalReport.Render("EXCELOPENXML", null));
                Response.End();
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error al imprimir en Excel el Reporte: " + nombre);
            }
        }


       /// <summary>
       /// Permite convertir un array de byte a imagen
       /// </summary>
       /// <param name="byteArrayIn"></param>
       /// <returns></returns>
        public Image GetImgArray(byte[] byteArrayIn)
        {
            using (MemoryStream mStream = new MemoryStream(byteArrayIn))
            {
                return Image.FromStream(mStream);
            }
        }

       /// <summary>
       /// Permite convertir una imagen a array de byte
       /// </summary>
       /// <param name="inImg"></param>
       /// <returns></returns>
        public static byte[] GetArrayImg(Image inImg)
        {
            ImageConverter imgCon = new ImageConverter();
            return (byte[])imgCon.ConvertTo(inImg, typeof(byte[]));
        }

        /// <summary>
        /// Permite redimencionar las imagenes
        /// </summary>
        /// <param name="newWidth">Ancho</param>
        /// <param name="newHeight">Alto</param>
        /// <param name="imgPhoto">Imagen a redimencionar</param>
        /// <returns>imagen con ajuste de tamaño</returns>
        public Image ResizeImage(int newWidth, int newHeight, Image imgPhoto)
        {
            //Image imgPhoto = Image.FromFile(stPhotoPath);

            int sourceWidth = imgPhoto.Width;
            int sourceHeight = imgPhoto.Height;

            //Consider vertical pics
            if (sourceWidth < sourceHeight)
            {
                int buff = newWidth;

                newWidth = newHeight;
                newHeight = buff;
            }

            Bitmap bmPhoto = new Bitmap(newWidth, newHeight,
                          PixelFormat.Format24bppRgb);

            bmPhoto.SetResolution(imgPhoto.HorizontalResolution,
                         imgPhoto.VerticalResolution);

            Graphics grPhoto = Graphics.FromImage(bmPhoto);
            grPhoto.Clear(Color.Transparent);
            grPhoto.InterpolationMode =
                System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            grPhoto.DrawImage(imgPhoto,
                new Rectangle(0, 0, newWidth, newHeight));

            grPhoto.Dispose();
            imgPhoto.Dispose();
            return bmPhoto;
        }

    }

    /// <summary>
    /// Prevent a controller or specific action from being cached in the web browser.
    /// For example - sign in, go to a secure page, sign out, click the back button.
    /// <seealso cref="https://stackoverflow.com/questions/6656476/mvc-back-button-issue/6656539#6656539"/>
    /// </summary>
    public class NoCacheAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var response = filterContext.HttpContext.Response;
            response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            response.Cache.SetValidUntilExpires(false);
            response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
        }
    }

    


}