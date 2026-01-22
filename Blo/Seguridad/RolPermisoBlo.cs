using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Dao.Seguridad;
using System.Reflection;

namespace Blo.Seguridad
{
    public class RolPermisoBlo : GenericBlo<SEG_ROL_PERMISO>, IRolPermisoBlo
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private IRolPermisoDao _rolPermisoDao;

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        public RolPermisoBlo(IRolPermisoDao rolPermisoDao)
            : base(rolPermisoDao)
        {
            _rolPermisoDao = rolPermisoDao;
        }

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
                lista = _rolPermisoDao.GetPermisosxRol(rol);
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
