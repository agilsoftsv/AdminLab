using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Seguridad;

namespace Blo.Seguridad
{
    public class BitacoraBlo : GenericBlo<SEG_LOG_AUDITORIA>, IBitacoraBlo
    {
        private IBitacoraDao _bitacoraDao;

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        [Inject]
        public BitacoraBlo(IBitacoraDao bitacoraDao)
            : base(bitacoraDao)
        {
            _bitacoraDao = bitacoraDao;
        }

        /// <summary>
        /// Metodo que permite obtener una lista de de PEP's.
        /// Ademas realiza la paginación de los datos, permite buscar por varios campos de un PEP
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de PEP's</returns>
        public IQueryable<dynamic> GetBitacora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                return _bitacoraDao.GetBitacora(out total, page, limit, sortBy, direction, searchString);
            }
            catch (Exception e)
            {
                log.Error("Error al obtener las Bitacoras: " + e);
                throw new Exception("Error al obtener las Bitacoras");
            }
        }


        /// <summary>
        /// Metodo para obtener el listado de bitacoras filtrados por un rango de fecha y un top que es el limite de registros a obtener
        /// </summary>
        /// <param name="fechaIni"></param>
        /// <param name="fechaFin"></param>
        /// <param name="top"></param>
        /// <returns></returns>
        public List<SEG_LOG_AUDITORIA> GetBitacoraByfecha(DateTime fechaIni, DateTime fechaFin, int top)
        {
            return _bitacoraDao.GetBitacoraByfecha(fechaIni, fechaFin, top);
        }
    }
}
