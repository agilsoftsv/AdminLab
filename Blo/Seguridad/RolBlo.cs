using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Dao.Seguridad;
using System.Transactions;
using System.Reflection;

namespace Blo.Seguridad
{
    public class RolBlo : GenericBlo<SEG_ROL>, IRolBlo
    {
        /// <summary>
        /// Instancia de la clase
        /// </summary>
        private IRolDao _rolDao;
        private IPermisoDao _permisoDao;
        private IRolPermisoDao _rolPermisoDao;

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        public RolBlo(IRolDao rolDao, IPermisoDao permisoDao, IRolPermisoDao rolPermisoDao)
            : base(rolDao)
        {
            _rolDao = rolDao;
            _permisoDao = permisoDao;
            _rolPermisoDao = rolPermisoDao;

        }

        /// <summary>
        /// Metodo que permite guadar los roles con los permisos asignados
        /// </summary>
        /// <param name="data"> objeto de SEG_ROL</param>
        /// <param name="idsPermisos">lista de ids de permisos asignados </param>
        public void SaveRoles(SEG_ROL data, int[] idsPermisos)
        {
            List<long> listRolPermiso = new List<long>();
            using (var scope = new TransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    _rolDao.Save(data);

                    listRolPermiso = _rolPermisoDao.GetDatosDetalle("ID_ROL", data.ID).Select(x => x.ID).ToList();

                    foreach (long item in listRolPermiso)
                        _rolPermisoDao.Remove(item);

                    if (idsPermisos != null)
                        foreach (int idPermiso in idsPermisos)
                        {
                            SEG_ROL_PERMISO permisos = new SEG_ROL_PERMISO();
                            permisos.ID_PERMISO = idPermiso;
                            permisos.ID_ROL = data.ID;

                            _rolPermisoDao.Save(permisos);
                        }

                    scope.Complete();
                }
                catch (Exception e)
                {
                    _rolPermisoDao.ErrorMensaje(e.Message,
                        this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                    throw new Exception("Error guardando Rol y Permisos");
                }
            }
        }

        /// <summary>
        /// Metodo que permite eliminar los roles junto con los permisos asignados
        /// </summary>
        /// <param name="idRol">Identificador del rol</param>
        public override void Remove(object idRol)
        {
            List<long> listRolPermiso = new List<long>();
            using (var scope = new TransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    listRolPermiso = _rolPermisoDao.GetDatosDetalle("ID_ROL", idRol).Select(x => x.ID).ToList();

                    if (listRolPermiso != null)
                        foreach (long item in listRolPermiso)
                            _rolPermisoDao.Remove(item);

                    _rolDao.Remove(idRol);

                    scope.Complete();
                }
                catch (Exception e)
                {
                    _rolDao.ErrorMensaje(e.Message,
                        this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                    throw new Exception("Error eliminando Rol y Permisos");
                }
            }
        }

        /// <summary>
        /// Metodo que permite obtener todo la información de los roles y sus permisos dentro de cada opción
        /// </summary>
        /// <returns>Lista de Roles</returns>
        public List<SEG_ROL> GetRolesInfo()
        {
            List<SEG_ROL> listaRoles = new List<SEG_ROL>();
            try
            {
                var listaPermisos = _rolPermisoDao.GetAll(true)
                .Select(x => new
                {
                    x.ID_PERMISO,
                    x.ID_ROL,
                    PERMISO = x.SEG_PERMISO.DESCRIPCION
                });

                var lista = _rolDao.GetAll()
                    .Select(x => new
                    {
                        x.ID,
                        x.NOMBRE,
                        x.DESCRIPCION,
                        ID_PERMISO = string.Join(", ", listaPermisos.Where(z => z.ID_ROL == x.ID).Select(z => z.ID_PERMISO)),
                        PERMISOS = string.Join(", ", listaPermisos.Where(z => z.ID_ROL == x.ID).Select(z => z.PERMISO))
                    }).ToArray();


                foreach (var item in lista)
                {
                    SEG_ROL roles = new SEG_ROL();
                    roles.ID = item.ID;
                    roles.DESCRIPCION = item.DESCRIPCION;
                    roles.NOMBRE = item.NOMBRE;
                    roles.ID_PERMISO = item.ID_PERMISO;
                    roles.PERMISOS = item.PERMISOS;
                    listaRoles.Add(roles);
                }
            }
            catch (Exception e)
            {
                _rolDao.ErrorMensaje(e.Message,
                    this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("Error obteniendo Roles y Permisos");
            }
            return listaRoles;
        }

    }
}
