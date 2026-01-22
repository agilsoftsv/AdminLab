using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;

namespace Web.Helpers
{
    public static class Helpers
    {
        public static MvcHtmlString BoxResumen(string codigo)
        {
            string resumenE = "";
             //
            resumenE = "<input id ='"+codigo+"' type='text' name='"+codigo+"' value='" +codigo+"'>";


            return new MvcHtmlString(resumenE);
        }

        public static MvcHtmlString BoxAqua(this HtmlHelper boxAqua,string titulo,string normal, string negrita)
        {
            string CajaAqua = "<div class='col-lg-3 col-xs-6'>"
                    + "<div class='small-box bg-aqua' style='background: linear-gradient(#4d4dff, #000080);'>"
                    + "<div class='icon' style='color:#7FFF00'>"
                          + "<i class='fa fa-arrow-circle-left'></i>"
                        + "</div><a onclick=Resumen('" + normal + "') class='small-box-footer'>"
                    + "<div class='inner'>"
                     + "<h3 style='text-align: left;'> "+" " + normal + "</h3>"
                      + "<p style='text-align: left;'> " + " " + titulo + "</p>"
                        + "</div>" +
                        "<a class='small-box-footer' style='background:#ff0000; font-size: 1.875em'>"
                        + "Actual: " + negrita + " <i class='fa fa-arrow-circle-right' style='color:white'> </i></a>"
                    + "</div>"
            + "</div>";                            

            return new MvcHtmlString(CajaAqua);

        }

        // Nuevo método auxiliar para leer archivos de disco y devolver Base64
        public static string GetBase64FromFile(string rutaRelativa)
        {           
            if (string.IsNullOrEmpty(rutaRelativa)) return string.Empty;
            // CRÍTICO: Usar HttpContext.Current.Server.MapPath para obtener la ruta física
            var server = HttpContext.Current.Server;

            try
            {
                string rutaFisica = server.MapPath(rutaRelativa);

                if (System.IO.File.Exists(rutaFisica))
                {
                    byte[] fileBytes = System.IO.File.ReadAllBytes(rutaFisica);
                    return Convert.ToBase64String(fileBytes);
                }
            }
            catch (Exception ex)
            {
                // En un Helper estático, generalmente no tienes acceso directo a log4net.
                // Idealmente, esta lógica de lectura de archivos se haría en el BLO o Controller.
                // Aquí, simplemente devolvemos null si falla.
                // System.Diagnostics.Debug.WriteLine($"Error al leer archivo de disco: {ex.Message}");
            }
            return null;
        }
    }
}