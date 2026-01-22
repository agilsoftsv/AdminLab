using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Modelos.Reportes
{
    public class ReporteImagenDTO
    {
        // Campos clave para la base de datos
        public long ID { get; set; }
        public long ID_EXAMEN { get; set; }
        public int TIPO_MUESTRA { get; set; }

        // Campos de la imagen
        public string FOTO_NOMBRE { get; set; }

        // Columna binaria antigua (si se usa)
        public byte[] FOTO { get; set; }

        // Columna de ruta de archivo nueva (CRÍTICO para la nueva lógica)
        public string RUTA_FOTO_FS { get; set; }

        // Campo auxiliar que contiene la imagen como Base64 (para el cliente/frontend)
        public string BASE64 { get; set; }

        // Campo auxiliar para el Reporte (si la imagen se carga en código)
        public byte[] IMAGEN_REPORTE { get; set; }
    }
}