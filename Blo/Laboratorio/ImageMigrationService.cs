using System;
using System.IO;
using System.Web;
using System.Linq;

namespace Blo.Laboratorio
{
    // Servicio de utilidad para manejar la lógica de I/O de archivos de imagen.
    public class ImageMigrationService
    {
        // Ruta relativa base que se guardará en la BD (web-friendly)
        private const string RUTA_RELATIVA_BASE = "~/Content/ExamenesImagenes";

        /// <summary>
        /// Guarda un binario de imagen en el File System, creando subcarpetas por ID_EXAMEN y TIPO_MUESTRA.
        /// Este método es compatible con la App de Consola (usando rutaFisicaBase) y la Web.
        /// </summary>
        /// <param name="imageBytes">Binario de la imagen (FOTO).</param>
        /// <param name="idExamen">ID del examen para la subcarpeta principal.</param>
        /// <param name="fileName">Nombre original del archivo (para obtener la extensión).</param>
        /// <param name="rutaFisicaBase">Ruta física de la carpeta raíz (solo usada en Consola, e.g., C:\...\Content\ExamenesImagenes).</param>
        /// <param name="tipoCarpeta">NUEVO: Cadena que define la subcarpeta basada en TIPO_MUESTRA (e.g., "1", "2", "0").</param>
        /// <returns>Ruta relativa al Content (e.g., ~/Content/ExamenesImagenes/123/1/nombre.jpg) para guardar en RUTA_FOTO_FS.</returns>
        public string GuardarBinarioEnCarpeta(byte[] imageBytes, long idExamen, string fileName, string rutaFisicaBase, string tipoCarpeta)
        {
            // --- LÓGICA DE DETECCIÓN DE ENTORNO ---
            string rutaFisicaRaiz;
            string rutaRelativaExamenTipo; // La ruta relativa completa para la BD

            // 1. Determinar la ruta física base (Raíz) y la ruta relativa base (ID_EXAMEN/TIPO_MUESTRA)

            // Si estamos en un entorno web (MVC Controller):
            if (HttpContext.Current != null && HttpContext.Current.Server != null)
            {
                // Ruta relativa: ~/Content/ExamenesImagenes/ID_EXAMEN/TIPO
                string rutaRelativaBaseExamen = Path.Combine(RUTA_RELATIVA_BASE, idExamen.ToString());
                rutaRelativaExamenTipo = Path.Combine(rutaRelativaBaseExamen, tipoCarpeta).Replace('\\', '/');

                // Ruta física base: C:\...\Content\ExamenesImagenes
                rutaFisicaRaiz = HttpContext.Current.Server.MapPath(RUTA_RELATIVA_BASE);

                if (string.IsNullOrEmpty(rutaFisicaRaiz))
                {
                    throw new InvalidOperationException("Server.MapPath devolvió una ruta nula. Revise la ruta base en la web.config.");
                }
            }
            // Si estamos en la aplicación de Consola (o fuera de contexto web):
            else
            {
                // Ruta física base: C:\...\Content\ExamenesImagenes (pasada por argumento)
                rutaFisicaRaiz = rutaFisicaBase;

                // Generamos la ruta relativa (web-friendly) para guardar en la BD
                string examenTipoPath = Path.Combine(idExamen.ToString(), tipoCarpeta);
                rutaRelativaExamenTipo = Path.Combine(RUTA_RELATIVA_BASE, examenTipoPath).Replace('\\', '/');

                if (string.IsNullOrEmpty(rutaFisicaRaiz) || !Directory.Exists(rutaFisicaRaiz))
                {
                    throw new InvalidOperationException("La ruta física base no es válida o no existe en la aplicación de Consola.");
                }
            }

            // --- LÓGICA DE GUARDADO EN DISCO ---

            // 2. Definir la ruta física de la subcarpeta FINAL (ID_EXAMEN/TIPO_MUESTRA)
            // Se calcula a partir de la Raiz + ID_EXAMEN + TIPO_MUESTRA
            string rutaFisicaExamenTipo = Path.Combine(rutaFisicaRaiz, idExamen.ToString(), tipoCarpeta);

            // 3. Crear la subcarpeta FINAL si no existe (crea toda la jerarquía si es necesario)
            if (!Directory.Exists(rutaFisicaExamenTipo))
            {
                Directory.CreateDirectory(rutaFisicaExamenTipo);
            }

            // 4. Definir nombre único para el archivo
            string extension = Path.GetExtension(fileName) ?? ".jpeg";
            if (string.IsNullOrWhiteSpace(extension)) extension = ".jpeg";

            // Usamos Guid para asegurar un nombre único (replicando AddImg)
            // Esto asegura que el nombre de archivo es único DENTRO de la subcarpeta.
            string nombreArchivo = $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{extension}";
            string rutaFisicaCompleta = Path.Combine(rutaFisicaExamenTipo, nombreArchivo);

            // 5. Escribir el archivo
            File.WriteAllBytes(rutaFisicaCompleta, imageBytes);

            // 6. Retornar la ruta relativa (web-friendly) para guardar en la BD
            // Ejemplo: ~/Content/ExamenesImagenes/123/1/nombre_unico.jpg
            return Path.Combine(rutaRelativaExamenTipo, nombreArchivo).Replace('\\', '/');
        }
    }
}