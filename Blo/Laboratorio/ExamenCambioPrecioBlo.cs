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
    public class ExamenCambioPrecioBlo : GenericBlo<PAT_EXAMEN_CAMBIO_PRECIO>, IExamenCambioPrecioBlo
    {
        private IExamenCambioPrecioDao _examenCambioPrecioDao;

            public ExamenCambioPrecioBlo(IExamenCambioPrecioDao examenCambioPrecioDao)
            : base (examenCambioPrecioDao)
        
            {
            _examenCambioPrecioDao = examenCambioPrecioDao;
            } 
        public List<PAT_EXAMEN_CAMBIO_PRECIO> GetCambios(long examen)
        {
            List<PAT_EXAMEN_CAMBIO_PRECIO> lista = new List<PAT_EXAMEN_CAMBIO_PRECIO>();

            try
            {
                lista = _examenCambioPrecioDao.GetCambios(examen);
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de cambios de precio");
            }
            return lista;
        }

        public IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction,  string searchString = null)
        {
            return _examenCambioPrecioDao.GetSolicitudes(out total, page, limit, sortBy, direction, searchString);
        }

        public IQueryable<dynamic> GetSolicitudesUsuario(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _examenCambioPrecioDao.GetSolicitudesUsuario(out total, page, limit, sortBy, direction, user, searchString);
        }
    }
}
