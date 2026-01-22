using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
    public interface INotificacionesBlo : IGenericBlo<PAT_NOTIFICACIONES>
    {
        List<PAT_NOTIFICACIONES> NotasbyID(int id_user);
        int CountNotasbyID(int id_user);
    }
}
