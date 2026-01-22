using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public interface INotificacionesDao : IGenericDao<PAT_NOTIFICACIONES>
    {
        List<PAT_NOTIFICACIONES> NotasbyID(int id_user);
        int CountNotasbyID(int id_user);
    }
}
