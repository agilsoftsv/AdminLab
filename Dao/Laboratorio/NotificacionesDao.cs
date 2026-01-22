using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Reflection;

namespace Dao.Laboratorio
{
    public class NotificacionesDao : GenericDao<PAT_NOTIFICACIONES>, INotificacionesDao
    {
      public List<PAT_NOTIFICACIONES> NotasbyID (int id_user)
        {
            List<PAT_NOTIFICACIONES> notas = new List<PAT_NOTIFICACIONES>();
            


            try
            {
                notas = _SQLDBEntities.PAT_NOTIFICACIONES.AsNoTracking()
                    .Where(x => (x.ID_USUARIO == id_user || x.ID_REMITENTE==id_user) && x.ESTADO == "N")                    
                    .OrderByDescending(x=> x.FECHA_CREACION)
                    .ToList();

                foreach (var item in notas)
                {
                    item.NOMBRE_REMITENTE = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(y => y.ID == item.ID_REMITENTE).FirstOrDefault().NOMBRE;
                    item.NOMBRE_DESTINATARIO = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(y => y.ID == item.ID_USUARIO).FirstOrDefault().NOMBRE;
                    var foto = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(y => y.ID == item.ID_REMITENTE).FirstOrDefault().FOTO;
                    item.FOTO_REMITENTE=Convert.ToBase64String(foto);
                    var foto2 = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(y => y.ID == item.ID_USUARIO).FirstOrDefault().FOTO;
                    item.FOTO_DESTINATARIO = Convert.ToBase64String(foto2);
                }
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
                notas = _SQLDBEntities.PAT_NOTIFICACIONES.AsNoTracking()
                    .Where(x => (x.ID_USUARIO == id_user || x.ID_REMITENTE == id_user) && x.ESTADO == "N")                  
                    .Count();               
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
