using System;
using System.IO;
using Ninject;
using Blo.Laboratorio;
// 🚨 ZONA 1: Agrega los 'using' necesarios para tus Módulos de Ninject.
// using Dao.NinjectModules; 
// using Blo.NinjectModules; 

namespace Laboratorio.Migracion
{
    class Program
    {
        // 🚨 ZONA 2: CONFIGURACIÓN CRÍTICA DE LA RUTA FÍSICA ABSOLUTA.
        // Copia y pega la ruta ABSOLUTA exacta donde tu IIS espera la carpeta "ExamenesImagenes".
        private const string RUTA_FISICA_IMAGENES_BASE = @"C:\Users\jos_a\Source\Repos\ORGANIZACION\LabPatologico\Web\Content\ExamenesImagenes";

        static void Main(string[] args)
        {
            Console.Title = "Laboratorio - Herramienta de Migración de Imágenes";
            Console.WriteLine("--- MIGRACIÓN DE BINARIOS DE DB A FILE SYSTEM ---");
            Console.WriteLine($"Ruta de Archivos (Física): {RUTA_FISICA_IMAGENES_BASE}");
            Console.WriteLine("\nPresione ENTER para INICIAR la migración o cualquier otra tecla para salir.");

            if (Console.ReadKey().Key != ConsoleKey.Enter) return;

            try
            {
                // 1. Configurar el Kernel de Ninject
                IKernel kernel = new StandardKernel();

                // 🚨 ZONA 3: Cargar tus módulos de inyección de dependencia
                // kernel.Load(new TuModuloDao()); 
                // kernel.Load(new TuModuloBlo()); 

                // 2. Obtener la instancia del BLO
                var bloImagenes = kernel.Get<IExamenesImagenesBlo>();

                // 3. Ejecutar la migración
                Console.WriteLine("\nIniciando proceso... (Esto puede tardar horas si el volumen es grande)");

                int count = bloImagenes.MigrarBinariosAFilesystem(RUTA_FISICA_IMAGENES_BASE);

                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"✅ ¡MIGRACIÓN COMPLETADA! {count} imágenes movidas y actualizadas en la DB.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("❌ Ocurrió un error grave durante la migración. Revise el detalle:");
                Console.WriteLine($"Mensaje: {ex.Message}");
                if (ex.InnerException != null) Console.WriteLine($"Causa: {ex.InnerException.Message}");
            }
            finally
            {
                Console.WriteLine("\nPresione ENTER para salir.");
                Console.ReadLine();
            }
        }
    }
}