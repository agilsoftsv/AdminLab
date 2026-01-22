using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
    public interface IExamenesBlo : IGenericBlo<PAT_EXAMENES>
    {
        /// <summary>
        /// Metodo que permite obtener una lista de examenes.
        /// Ademas realiza la paginación de los datos, permite buscar por 
        /// todas las columnas.
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de oficios</returns>
        IQueryable<dynamic> GetExamenes(out int total, int? page, int? limit, string sortBy, string direction,string idEstados, long idTipoMuestras, SEG_ROL_USUARIO user, string searchString = null);


        IQueryable<dynamic> GetExamenesColaboradores(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);

        IQueryable<dynamic> GetExamenesAdmin(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
        IQueryable<dynamic> GetAsignacionesColaborador(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null);
        IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null);
        IQueryable<dynamic> GetMisAsignacionesSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null);
        IQueryable<dynamic> GetCantidadExamenesPorTipo();
    }
}
