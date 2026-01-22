using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Reflection;

namespace Dao.Seguridad
{
    public class RolUsuarioDao : GenericDao<SEG_ROL_USUARIO>, IRolUsuarioDao
    {
        /// <summary>
        /// Obtiene el rol de un usuario
        /// </summary>
        /// <param name="user">codigo de usuario</param>
        /// <returns>SEG_ROL_USUARIO</returns>
        public SEG_ROL_USUARIO GetRolUsuario(string user)
        {
            SEG_ROL_USUARIO rol = new SEG_ROL_USUARIO();
            try
            {
                rol = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking()
                    .Where(x => x.USUARIO == user)
                    .Single();
            }
            catch (Exception e)
            {
                ErrorMensaje("Error al obtener usuario",
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return rol;
        }

        /// <summary>
        /// Metodo que obtiene lista de patologos
        /// </summary>
        /// <returns>Lista de usuarios definidos como patologos</returns>
        public List<SEG_ROL_USUARIO> GetPatologos()
        {
            List<SEG_ROL_USUARIO> patologos = new List<SEG_ROL_USUARIO>();
            try
            {
                patologos = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking()
                    .Where(x => x.IS_PATOLOGO == true)
                    .ToList();
            }
            catch (Exception e)
            {
                ErrorMensaje("Error cargando listado de patologos",
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return patologos;
        }
    }
}
