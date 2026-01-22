using System;

namespace Model.Laboratorio 
{
    public class ImagenPendienteDto
    {
        public long ID { get; set; }
        public long ID_EXAMEN { get; set; }
        public int? TIPO_MUESTRA { get; set; }
    }
}