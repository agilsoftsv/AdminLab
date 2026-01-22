using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class SolicitudDao : GenericDao<PAT_SOLICITUD>, ISolicitudDao
    {
        public IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, string idEstados, long idTipoMuestras,  string searchString = null)
        {
            try
            {

                List<PAT_SOLICITUD> lista = new List<PAT_SOLICITUD>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "CREADO_EN" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                List<int> idsClientes = _SQLDBEntities.SEG_USUARIOS_CLIENTES.Select(x => x.ID_CLIENTES).ToList();
                List<int> idsHospitales = _SQLDBEntities.SEG_USUARIOS_HOSPITALES.Select(x => x.ID_HOSPITALES).ToList();
                //int idPatologo = user.IS_PATOLOGO == true ? user.ID : 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString) &&                        
                        ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)))                        
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString) &&
                        ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)))
                        .Count();
                }
                else
                {
                    lista = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)) &&
                        ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)))                        
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)) &&
                        ((idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)))
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.SOLICITUD,                    
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    x.ID_PACIENTE,
                    CLIENTE = _SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,                    
                    x.ESTADO,                   
                    x.DESCRIPCION,
                    x.ID_COLABORADOR,
                    COLABORADOR=_SQLDBEntities.ADM_COLABORADORES.AsNoTracking().Where(l=>l.ID==x.ID_COLABORADOR).FirstOrDefault().DESCRIPCION,                                       
                    HOSPITAL =_SQLDBEntities.ADM_HOSPITALES.AsNoTracking().Where(h=>h.ID==x.ID_HOSPITAL).FirstOrDefault().NOMBRE,                    
                    TIPO_MUESTRA =_SQLDBEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(m=>m.ID==x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,                    
                    PACIENTE =_SQLDBEntities.PAT_PACIENTES.AsNoTracking().Where(p=>p.ID==x.ID_PACIENTE).FirstOrDefault().NOMBRE,                    
                    x.CREADO_EN,
                    x.CREADO_POR,
                    x.ID_ASIGNO,
                    x.FECHA_ASIGNACION,
                    x.FECHA_MUESTRA
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de solicitudes: " + e);
                throw new Exception("Error al obtener lista de solicitudes");
            }
        }

        public IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {

                List<PAT_SOLICITUD> lista = new List<PAT_SOLICITUD>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {

                    lista = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                       .Where(x =>
                            x.ESTADO == "ASIGNADO" &&
                            x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                            .Where(x =>
                              x.ESTADO == "ASIGNADO" &&
                              x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => x.ESTADO == "ASIGNADO" && x.ID_COLABORADOR == user.ID_COLABORADOR)                        
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(x => x.ESTADO == "ASIGNADO" && x.ID_COLABORADOR == user.ID_COLABORADOR)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID,
                    x.SOLICITUD,
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    CLIENTE = _SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,                                        
                    x.ESTADO,                   
                    x.ESTADO_COLABORADOR,
                    HOSPITAL = _SQLDBEntities.ADM_HOSPITALES.AsNoTracking().Where(h=> h.ID == x.ID_HOSPITAL).FirstOrDefault().NOMBRE,
                    TIPO_MUESTRA = _SQLDBEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(t=>t.ID==x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                    PACIENTE = _SQLDBEntities.PAT_PACIENTES.AsNoTracking().Where(p=> p.ID == x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                    COLABORADOR = _SQLDBEntities.ADM_COLABORADORES.AsNoTracking().Where(c => c.ID == x.ID_COLABORADOR).FirstOrDefault().DESCRIPCION,
                    x.CREADO_EN,
                    x.FECHA_ASIGNACION
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener SOLICITUDES Asignados por usuario: " + e);
                throw new Exception("Error al obtener SOLLICITUDES Asignados por usuario");
            }
        }


    }
}
