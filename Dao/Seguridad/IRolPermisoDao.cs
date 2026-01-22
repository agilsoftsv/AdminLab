using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Seguridad
{
    public interface IRolPermisoDao : IGenericDao<SEG_ROL_PERMISO>
    {
        /// <summary>
        /// Obtiene una lista de permisos por rol
        /// </summary>
        /// <param name="rol">ID del rol</param>
        /// <returns>Lista SEG_OPCION</returns>
        List<SEG_ROL_PERMISO> GetPermisosxRol(int rol);
    }
}
