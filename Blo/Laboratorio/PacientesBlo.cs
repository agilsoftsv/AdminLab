using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Laboratorio;

namespace Blo.Laboratorio
{
    public class PacientesBlo : GenericBlo<PAT_PACIENTES>, IPacientesBlo
    {
        private IPacientesDao _pacientesDao;

        public PacientesBlo(IPacientesDao pacientesDao)
        : base(pacientesDao)
        {
            _pacientesDao = pacientesDao;
        }

        /// <summary>
        /// Metodo que permite obtener una lista de pacientes pendientes.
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
        public IQueryable<dynamic> GetPacientes(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _pacientesDao.GetPacientes(out total, page, limit, sortBy, direction, searchString);
        }
    }
}
