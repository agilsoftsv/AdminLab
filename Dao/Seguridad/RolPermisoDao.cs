using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Reflection;

namespace Dao.Seguridad
{
    public class RolPermisoDao: GenericDao<SEG_ROL_PERMISO>,IRolPermisoDao
    {
        /// <summary>
        /// Obtiene una lista de permisos por rol
        /// </summary>
        /// <param name="rol">ID del rol</param>
        /// <returns>Lista SEG_OPCION</returns>
        public List<SEG_ROL_PERMISO> GetPermisosxRol(int rol)
        {
            List<SEG_ROL_PERMISO> lista = new List<SEG_ROL_PERMISO>();

            try
            {
                lista = _SQLDBEntities.SEG_ROL_PERMISO
                    .Where(x => x.ID_ROL == rol)
                    .ToList();
            }
            catch (Exception e)
            {
                ErrorMensaje("Error cargando listado de permisos por rol",
                   this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return lista;
        }
    }
}
