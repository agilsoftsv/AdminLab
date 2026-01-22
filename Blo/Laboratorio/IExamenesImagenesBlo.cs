using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
    public interface IExamenesImagenesBlo : IGenericBlo<PAT_EXAMENES_IMAGENES>
    {
        /// <summary>
        /// Migra todas las imágenes almacenadas como binario (FOTO) a la carpeta de archivos (FS)
        /// y actualiza la ruta en la base de datos (RUTA_FOTO_FS).
        /// </summary>
        /// <returns>El número de registros de imagen migrados exitosamente.</returns>
        int MigrarBinariosAFilesystem(string rutaFisicaBaseWeb);
        ImageMigrationService GetMigrationService();
    }
}
