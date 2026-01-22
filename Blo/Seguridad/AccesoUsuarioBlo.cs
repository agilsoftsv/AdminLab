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
    public class AccesoUsuarioBlo : GenericBlo<SEG_ACCESO_USUARIO>, IAccesoUsuarioBlo
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private IAccesoUsuarioDao _accesoUsuarioDao;

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        public AccesoUsuarioBlo(IAccesoUsuarioDao accesoUsuarioDao)
            : base(accesoUsuarioDao)
        {
            _accesoUsuarioDao = accesoUsuarioDao;
        }

        /// <summary>
        /// Obtiene una lista de opciones filtradas por rol
        /// </summary>
        /// <param name="rol">ID del rol</param>
        /// <returns>Lista SEG_OPCION</returns>
        public List<SEG_OPCION> GetOpcionesxPerfil(int rol)
        {
            List<SEG_OPCION> lista = new List<SEG_OPCION>();
            try
            {
                lista = _accesoUsuarioDao.GetOpcionesxPerfil(rol);
            }
            catch (Exception e)
            {
                _accesoUsuarioDao.ErrorMensaje(e.Message,
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return lista;
        }

        /// <summary>
        /// Obtiene una lista accesos
        /// </summary>
        /// <param name="modulo">ID del modulo</param>
        /// <param name="perfil">ID del rol</param>
        /// <param name="acceso">Estado del activo o inactivo</param>
        /// <returns>Lista</returns>
        public List<SEG_ACCESO_USUARIO> GetOpcionesxPerfil(int modulo, int perfil, bool acceso)
        {
            List<SEG_ACCESO_USUARIO> lista = new List<SEG_ACCESO_USUARIO>();
            try
            {
                lista = _accesoUsuarioDao.GetOpcionesxPerfil(modulo, perfil, acceso);
            }
            catch (Exception e)
            {
                _accesoUsuarioDao.ErrorMensaje(e.Message,
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }
            return lista;
        }
    }
}
