using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Reflection;
using Model;
using Model.Laboratorio; // <--- ¡NUEVO USING para ImagenPendienteDto!
using Ninject;
using Dao.Laboratorio;
using Blo;
using System.IO;

namespace Blo.Laboratorio
{
    // Hereda de GenericBlo y tu interfaz IExamenesImagenesBlo
    public class ExamenesImagenesBlo : GenericBlo<PAT_EXAMENES_IMAGENES>, IExamenesImagenesBlo
    {
        private IExamenesImagenesDao _examenesImagenesDao;
        // Asumo que tienes una interfaz IImageMigrationService e implementa ImageMigrationService
        private readonly ImageMigrationService _migrationService;

        public ExamenesImagenesBlo(IExamenesImagenesDao examenesImagenesDao)
            : base(examenesImagenesDao)
        {
            _examenesImagenesDao = examenesImagenesDao;
            // Inicialización del servicio auxiliar (Asegúrate que el constructor sea público)
            _migrationService = new ImageMigrationService();
        }

        public ImageMigrationService GetMigrationService()
        {
            return _migrationService;
        }

        /// <summary>
        /// Implementación de la migración de binarios de la BD al FileSystem.
        /// Utiliza proyección por IDs y TIPO_MUESTRA para optimizar la memoria y organizar las carpetas.
        /// </summary>
        public int MigrarBinariosAFilesystem(string rutaFisicaBaseWeb)
        {
            int contadorExitoso = 0;

            try
            {
                // 1. PROYECCIÓN: Obtener SOLO los IDs y el TIPO_MUESTRA (List<ImagenPendienteDto>).
                List<ImagenPendienteDto> dtosParaMigrar = _examenesImagenesDao.ObtenerImagenesPendientesParaMigrar();

                Console.WriteLine($"Iniciando migración de {dtosParaMigrar.Count} registros...");

                // 2. ITERACIÓN INDIVIDUAL
                // Cambiamos 'idsParaMigrar' por 'dtosParaMigrar'
                foreach (ImagenPendienteDto dto in dtosParaMigrar)
                {
                    try
                    {
                        // 3. CARGA BAJO DEMANDA: Obtener el objeto completo (incluyendo FOTO)
                        // Usamos el ID del DTO
                        PAT_EXAMENES_IMAGENES imagen = _examenesImagenesDao.GetById(dto.ID);

                        // Validación de seguridad antes de procesar
                        if (imagen != null && imagen.FOTO != null && imagen.FOTO.Length > 0)
                        {
                            // 4. Determinar el nombre de la subcarpeta por TIPO_MUESTRA
                            // Usamos "0" si es nulo (para un tipo desconocido/sin clasificar)
                            string tipoCarpeta = dto.TIPO_MUESTRA.HasValue ? dto.TIPO_MUESTRA.Value.ToString() : "0";

                            // 5. Guardar el binario en la carpeta y obtener la ruta relativa
                            // ¡Añadimos el nuevo argumento 'tipoCarpeta'!
                            string rutaRelativaFS = _migrationService.GuardarBinarioEnCarpeta(
                                imagen.FOTO,
                                dto.ID_EXAMEN, // Usamos ID_EXAMEN del DTO
                                imagen.FOTO_NOMBRE ?? $"imagen_{imagen.ID}.jpeg",
                                rutaFisicaBaseWeb,
                                tipoCarpeta // <--- ¡NUEVO ARGUMENTO!
                            );

                            // 6. Actualizar la entidad en memoria y Persistir el cambio
                            imagen.RUTA_FOTO_FS = rutaRelativaFS;
                           // imagen.FOTO = new byte[0]; ; // CRÍTICO: ¡Liberar el espacio del binario!
                            this.Save(imagen);

                            contadorExitoso++;
                            if (contadorExitoso % 100 == 0)
                            {
                                // Cambiamos el .Count para usar el del DTOsParaMigrar
                                Console.WriteLine($"Procesados: {contadorExitoso} / {dtosParaMigrar.Count}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejo de errores a nivel de registro (para continuar con la migración)
                        // Usamos el ID del DTO para el log
                        Console.WriteLine($"ERROR al migrar imagen ID: {dto.ID}. Mensaje: {ex.Message}");
                        // Aquí puedes usar tu mecanismo de logueo de errores:
                        // log.Error(...); 
                    }
                }
            }
            catch (Exception ex)
            {
                // Captura errores graves 
                throw new Exception("Error fatal durante la fase de migración de binarios.", ex);
            }

            return contadorExitoso;
        }
    }
}