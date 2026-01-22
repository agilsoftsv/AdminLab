using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Laboratorio;
using System.Reflection;

namespace Blo.Laboratorio
{
   public class NotificacionesBlo : GenericBlo<PAT_NOTIFICACIONES>, INotificacionesBlo
   {
       private INotificacionesDao _notificacionesDao;
       
          public NotificacionesBlo(INotificacionesDao notificacionesDao)
          : base(notificacionesDao)
          {
              _notificacionesDao =notificacionesDao;
          }

        public List<PAT_NOTIFICACIONES> NotasbyID(int id_user)
        {
            List<PAT_NOTIFICACIONES> notas = new List<PAT_NOTIFICACIONES>();
            try
            {
                notas = _notificacionesDao.NotasbyID(id_user);
                    
            }
            catch (Exception e)
            {
                ErrorMensaje("Error cargando listado de notas",
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return notas;
        }

        public int CountNotasbyID(int id_user)
        {
            int notas = 0;



            try
            {
                notas = _notificacionesDao.CountNotasbyID(id_user);
            }
            catch (Exception e)
            {
                ErrorMensaje("Error cargando listado de notas",
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return notas;
        }
    }
}
