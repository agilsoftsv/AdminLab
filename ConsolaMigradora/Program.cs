using System;
using Ninject;
using Blo.Laboratorio;
using System.IO;
using Blo;
using Web.Controllers;
using System.Threading.Tasks;

namespace LaboratorioMigracion
{
    class Program
    {
        // CAMBIO CLAVE: El método Main debe ser 'async Task'
        static async Task Main(string[] args)
        {
            string rutaFisicaBaseWeb = @"C:\Users\jos_a\Source\Repos\ORGANIZACION\LabPatologico\Web\Content\ExamenesImagenes";
            StandardKernel kernel = null;

            // 1. CORRECCIÓN: Declaramos 'count' aquí, fuera de los bloques de lógica.
            int count = 0;

            // 1. VERIFICACIÓN DE CARPETA DESTINO
            try
            {
                if (!Directory.Exists(rutaFisicaBaseWeb))
                {
                    Console.WriteLine($"Creando directorio: {rutaFisicaBaseWeb}");
                    Directory.CreateDirectory(rutaFisicaBaseWeb);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error crítico al intentar crear el directorio: {ex.Message}");
                Console.WriteLine("Asegúrese de tener permisos de escritura en esa ubicación.");
                Console.ReadLine();
                return;
            }

            // ----------------------------------------------------
            // 2. INYECCIÓN DE DEPENDENCIAS (Ninject) 
            // ----------------------------------------------------
            try
            {
                kernel = new StandardKernel();
                kernel.Load(new NinjectBlo());
                kernel.Load(new ViewNinject());

                IExamenesImagenesBlo examenesImagenesBlo = kernel.Get<IExamenesImagenesBlo>();

                // ----------------------------------------------------
                // 3. PROCESO DE MIGRACIÓN 
                // ----------------------------------------------------
                if (examenesImagenesBlo != null)
                {
                    Console.WriteLine("----------------------------------------------------------");
                    Console.WriteLine("--- INICIANDO MIGRACIÓN DE BINARIOS A FILE SYSTEM ---");
                    Console.WriteLine($"Ruta de Archivos (Física): {rutaFisicaBaseWeb}");
                    Console.WriteLine("Presione ENTER para INICIAR la migración...");
                    Console.ReadLine();

                    // 2. CORRECCIÓN: Solo asignamos el valor, NO re-declaramos.
                    // Usamos Task.Run para evitar deadlocks/problemas de contexto.
                    count = await Task.Run(() => examenesImagenesBlo.MigrarBinariosAFilesystem(rutaFisicaBaseWeb));

                    Console.WriteLine($"\nMigración completada. Registros actualizados: {count}");
                }
            }
            catch (Exception ex)
            {
                // ... (Bloque de manejo de errores idéntico al original)
                Console.WriteLine("\n? Ocurrió un error grave durante la inicialización o migración. Revise el detalle:");

                if (ex.Message.Contains("IExamenesImagenesBlo") || ex.Message.Contains("No matching bindings"))
                {
                    Console.WriteLine("Posible ERROR de BINDING: Asegúrese de que ambos módulos, NinjectBlo y ViewNinject, se carguen correctamente.");
                }

                Console.WriteLine($"Mensaje: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }

                // Recordatorio crítico para el error de TypeInitializationException
                if (ex.GetType() == typeof(TypeInitializationException))
                {
                    Console.WriteLine("\n*** SUGERENCIA CRÍTICA: El error de inicialización de tipo suele ser por conflictos de ensamblados (async/await). Asegúrese de haber añadido el bloque <runtime> con los 'bindingRedirects' en su App.config.");
                }

            }

            Console.WriteLine("Presione ENTER para salir.");
            Console.ReadLine();
        }
    }
}