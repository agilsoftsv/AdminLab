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
   public class ExamenesBlo : GenericBlo<PAT_EXAMENES>, IExamenesBlo
   {
       private IExamenesDao _examenesDao;
       
          public ExamenesBlo(IExamenesDao examenesDao)
          : base(examenesDao)
          {
              _examenesDao =examenesDao;
          }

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
       public IQueryable<dynamic> GetExamenes(out int total, int? page, int? limit, string sortBy, string direction,string idEstados, long idTipoMuestras, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _examenesDao.GetExamenes(out total, page, limit, sortBy, direction,idEstados, idTipoMuestras, user, searchString);
        }


        public IQueryable<dynamic> GetExamenesColaboradores(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _examenesDao.GetExamenesColaboradores(out total, page, limit, sortBy, direction, searchString);
        }

        public IQueryable<dynamic> GetExamenesAdmin(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            return _examenesDao.GetExamenesAdmin(out total, page, limit, sortBy, direction, searchString);
        }

        public IQueryable<dynamic> GetAsignacionesColaborador(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _examenesDao.GetAsignacionesColaborador(out total, page, limit, sortBy, direction, user, searchString);
        }

        public IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _examenesDao.GetMisAsignaciones(out total, page, limit, sortBy, direction, user, searchString);
        }
        public IQueryable<dynamic> GetMisAsignacionesSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _examenesDao.GetMisAsignacionesSolicitudes(out total, page, limit, sortBy, direction, user, searchString);
        }
        public IQueryable<dynamic> GetCantidadExamenesPorTipo()
        {
            return _examenesDao.GetCantidadExamenesPorTipo();
        }
    }
}
