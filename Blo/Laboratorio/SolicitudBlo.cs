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
   public class SolicitudBlo : GenericBlo<PAT_SOLICITUD>, ISolicitudBlo
    {

        private ISolicitudDao _solicitudesDao;

        public SolicitudBlo(ISolicitudDao solicitudesDao)
          : base(solicitudesDao)
          {
            _solicitudesDao = solicitudesDao;
        }


        public IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, string idEstados, long idTipoMuestras,  string searchString = null)
        {
            return _solicitudesDao.GetSolicitudes(out total, page, limit, sortBy, direction, idEstados, idTipoMuestras, searchString);
        }
        public IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            return _solicitudesDao.GetMisAsignaciones(out total, page, limit, sortBy, direction, user, searchString);
        }

    }
}
