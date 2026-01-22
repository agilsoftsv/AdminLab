using System;
using System.Reflection; // Necesario para Assembly
using Ninject; // Necesario para StandardKernel
using Blo.Laboratorio; // Necesario para IExamenesImagenesBlo

namespace MigracionImagenes
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Inicializar el Kernel de Ninject
            StandardKernel kernel = new StandardKernel();

            // 2. Cargar los bindings (la configuración de Ninject)
            // Ya que tu clase de binding (NinjectBlo.cs) reside en el proyecto 'Blo', 
            // solo necesitamos cargar ese ensamblado.
            try
            {
                // **ESTA LÍNEA ES LA CLAVE**
                // Le dice a Ninject: "Busca los bindings en el DLL llamado 'Blo'"
                kernel.Load(Assembly.Load("Blo"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando ensamblado 'Blo': {ex.Message}");
                Console.WriteLine("Asegúrese de que el proyecto 'Blo' compile y esté referenciado correctamente.");
                Console.ReadLine();
                return;
            }

            // 3. Obtener la instancia de la clase de negocio
            IExamenesImagenesBlo examenesImagenesBlo = kernel.Get<IExamenesImagenesBlo>();

            // 4. Ejecutar el método de migración
            string rutaFisicaBaseWeb = @"C:\Users\jos_a\Source\Repos\ORGANIZACION\LabPatologico\Web\Content\ExamenesImagenes";

            Console.WriteLine("--- INICIANDO MIGRACIÓN DE BINARIOS A FILE SYSTEM ---");
            Console.WriteLine($"Ruta de Archivos (Física): {rutaFisicaBaseWeb}");
            Console.WriteLine("Presione ENTER para INICIAR la migración o cualquier otra tecla para salir.");
            Console.ReadLine(); // Pausa

            try
            {
                int count = examenesImagenesBlo.MigrarBinariosAFilesystem(rutaFisicaBaseWeb);
                Console.WriteLine($"\nMigración completada. Registros actualizados: {count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n? Ocurrió un error grave durante la migración. Revise el detalle:");
                Console.WriteLine($"Mensaje: {ex.Message}");
                // Puedes agregar un log más detallado aquí si es necesario
            }

            Console.WriteLine("Presione ENTER para salir.");
            Console.ReadLine();
        }
    }
}