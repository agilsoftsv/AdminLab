using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Dao.Seguridad;
using System.Reflection;
using System.Transactions;
using Blo.Seguridad;

namespace Blo.Seguridad
{
    public class RolUsuarioBlo : GenericBlo<SEG_ROL_USUARIO>, IRolUsuarioBlo
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private IRolUsuarioDao _rolUsuarioDao;
        private IParametroDao _parametroDao;
        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        public RolUsuarioBlo(IRolUsuarioDao rolUsuarioDao, IParametroDao parametroDao)
            : base(rolUsuarioDao)
        {
            _rolUsuarioDao = rolUsuarioDao;
            _parametroDao = parametroDao;
        }

        /// <summary>
        /// Obtiene el rol de un usario
        /// </summary>
        /// <param name="user">codigo de usuario</param>
        /// <returns>SEG_ROL_USUARIO</returns>
        public SEG_ROL_USUARIO GetRolUsuario(string user)
        {
            SEG_ROL_USUARIO rol = new SEG_ROL_USUARIO();
            try
            {
                rol = _rolUsuarioDao.GetRolUsuario(user);
            }
            catch (Exception e)
            {
                _rolUsuarioDao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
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
                patologos = _rolUsuarioDao.GetPatologos();
            }
            catch (Exception e)
            {
                _rolUsuarioDao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return patologos;
        }
    }
}
