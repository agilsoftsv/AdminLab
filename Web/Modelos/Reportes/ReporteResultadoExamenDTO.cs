using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Modelos.Reportes
{
    public class ReporteResultadoExamenDTO
    {
        // ======================================================================
        // CAMPOS ORIGINALES DE VIEW_RESULTADO_EXAMEN
        // ======================================================================

        public long ID_EXAMEN { get; set; }
        public string TIPO_EXAMEN { get; set; }
        public string CODIGO { get; set; }
        public string CODIGO_BARRA { get; set; }

        public long? ID_HOSPITAL { get; set; } 
        public string HOSPITAL { get; set; }
        public long? ID_TIPO_MUESTRA { get; set; } 
        public string MUESTRA { get; set; }
        public long ID_PACIENTE { get; set; }
        public string PACIENTE { get; set; }
        public string SEXO { get; set; }

        public int? EDAD { get; set; } 
        public long ID_CLIENTE { get; set; }
        public string MEDICO { get; set; }
        public long ID_ASEGURADORA { get; set; }
        public string ASEGURADORA { get; set; }

        public string DIAGNOSTICO { get; set; }
        public string MACROSCOPICO { get; set; }
        public string MICROSCOPICO { get; set; }

        public string ESTADO { get; set; }

        public DateTime? FECHA_REPORTE { get; set; } 
        public DateTime? FECHA_RECIBIDA { get; set; } 

        // Estos se mantienen string, pero necesitan conversión explícita en el SELECT
        public string MACRO { get; set; }
        public string MICRO { get; set; }
        public string DIAG { get; set; }

        public byte[] FIRMA { get; set; }
        public string PATOLOGO { get; set; }
        public string EXPEDIENTE { get; set; }

        public byte[] FOTO { get; set; }
        public string RUTA_FOTO_FS { get; set; }

        // ======================================================================
        // CAMPOS NUEVOS PARA LA JUSTIFICACIÓN (Solución al error ArgumentException)
        // ======================================================================

        public string DIAGNOSTICO_JUSTIFICADO { get; set; }
        public string MACROSCOPICO_JUSTIFICADO { get; set; }
        public string MICROSCOPICO_JUSTIFICADO { get; set; }
    }
}