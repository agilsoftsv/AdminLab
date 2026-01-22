using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class ExamenCambioPrecioDao : GenericDao<PAT_EXAMEN_CAMBIO_PRECIO>, IExamenCambioPrecioDao
    {
        public List<PAT_EXAMEN_CAMBIO_PRECIO> GetCambios(long examen)
        {
            List<PAT_EXAMEN_CAMBIO_PRECIO> lista = new List<PAT_EXAMEN_CAMBIO_PRECIO>();
            try
            {
                lista = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                    .Where(x => x.ID_EXAMEN == examen)
                    .ToList();
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de cambios de precio");
            }
            return lista;
        }

        public IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {                         
                try
                {

                    List<PAT_EXAMEN_CAMBIO_PRECIO> lista = new List<PAT_EXAMEN_CAMBIO_PRECIO>();
                    int start = (page.Value - 1) * limit.Value;
                    sortBy = sortBy == null ? "FECHA_SOLICITA" : sortBy;
                    direction = direction == null ? "desc" : direction;
                    total = 0;

                    //Buscar
                    if (!string.IsNullOrWhiteSpace(searchString))
                    {

                        lista = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                           .Where(x =>(x.PAT_EXAMENES.CODIGO + " " + x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE + " " + x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper()))
                            .OrdenarGrid(sortBy, direction)
                            .Skip(start)
                            .Take(limit.Value)
                            .ToList();

                        total = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                                   .Where(x => (x.PAT_EXAMENES.CODIGO + " " + x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE + " " + x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper()))
                                   .Count();

                    }
                    else
                    {
                        lista = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()                              
                            .OrdenarGrid(sortBy, direction)
                            .Skip(start)
                            .Take(limit.Value)
                            .ToList();


                        total = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()                                
                              .Count();

                    }
                var records = lista.Select(x => new
                    {
                        x.ID,
                        x.ID_EXAMEN,
                        CODIGO= x.PAT_EXAMENES.CODIGO,
                        CLIENTE = x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE,
                        PACIENTE = x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE,
                        SOLICITA= _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u=>u.ID==x.ID_USUARIO_SOLICITA).FirstOrDefault().NOMBRE,
                        PRECIO=x.PAT_EXAMENES.PRECIO_PAGO,
                        x.PRECIO_SOLICITA,
                        x.RAZON,
                        x.FECHA_SOLICITA,
                        x.PRECIO_AUTORIZA,
                        x.ESTADO_SOLICITUD,                 
                        ESTADO= (x.ESTADO_SOLICITUD == 0 ? "Solicitado" : x.ESTADO_SOLICITUD == 1 ? "Aprobado" : x.ESTADO_SOLICITUD == 1 ? "Rechazado" : "Pendiente"),
                        AUTORIZA=(x.ID_USUARIO_AUTORIZA!=null ? _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_USUARIO_AUTORIZA).FirstOrDefault().NOMBRE :""),
                        x.FECHA_AUTIROZA,
                        x.OBSERVACION
                    }).AsQueryable();

                return records;
            }


                catch (Exception e)
                {
                    log.Error("Error al obtener SOLICITUDES de cambio de precio: " + e);
                    throw new Exception("Error al obtener SOLICITUDES de cambio de precio");
                }
            }

        public IQueryable<dynamic> GetSolicitudesUsuario(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {

                List<PAT_EXAMEN_CAMBIO_PRECIO> lista = new List<PAT_EXAMEN_CAMBIO_PRECIO>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "FECHA_SOLICITA" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {

                    lista = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                       .Where(x => x.ID_USUARIO_SOLICITA== user.ID && (x.PAT_EXAMENES.CODIGO + " " + x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE + " " + x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper()))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                               .Where(x => x.ID_USUARIO_SOLICITA == user.ID && (x.PAT_EXAMENES.CODIGO + " " + x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE + " " + x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper()))
                               .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                        .Where(x => x.ID_USUARIO_SOLICITA == user.ID)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMEN_CAMBIO_PRECIO.AsNoTracking()
                        .Where(x => x.ID_USUARIO_SOLICITA == user.ID)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID_EXAMEN,
                    CODIGO = x.PAT_EXAMENES.CODIGO,
                    CLIENTE = x.PAT_EXAMENES.ADM_CLIENTES.NOMBRE,
                    PACIENTE = x.PAT_EXAMENES.PAT_PACIENTES.NOMBRE,
                    SOLICITA = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == user.ID).FirstOrDefault().NOMBRE,
                    x.PRECIO_SOLICITA,
                    x.RAZON,
                    x.FECHA_SOLICITA,
                    x.PRECIO_AUTORIZA,
                    x.ESTADO_SOLICITUD,
                    ESTADO = (x.ESTADO_SOLICITUD == 0 ? "Solicitado" : x.ESTADO_SOLICITUD == 1 ? "Aprobado" : x.ESTADO_SOLICITUD == 1 ? "Rechazado" : "Pendiente"),
                    AUTORIZA = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_USUARIO_AUTORIZA).FirstOrDefault().NOMBRE,
                    x.FECHA_AUTIROZA,
                    x.OBSERVACION
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener SOLICITUDES de cambio de precio: " + e);
                throw new Exception("Error al obtener SOLICITUDES de cambio de precio");
            }
        }

    }
}
