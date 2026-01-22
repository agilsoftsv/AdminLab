using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class ExamenesDao : GenericDao<PAT_EXAMENES>, IExamenesDao
    {
        /// <summary>
        /// Metodo que permite obtener una lista de examenes.
        /// Ademas realiza la paginación de los datos, permite buscar por 
        /// todas las columnas.
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de oficios</returns>
        public IQueryable<dynamic> GetExamenes(out int total, int? page, int? limit, string sortBy, string direction, string idEstados, long idTipoMuestras, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {

                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "FECHA_RECIBIDA" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                List<int> idsClientes = user.SEG_USUARIOS_CLIENTES.Select(x => x.ID_CLIENTES).ToList();
                List<int> idsHospitales = user.SEG_USUARIOS_HOSPITALES.Select(x => x.ID_HOSPITALES).ToList();
                int idPatologo = user.IS_PATOLOGO == true ? user.ID : 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString) &&
                        ((idEstados == PAT_EXAMENES.ESTADO_TODO ? 1 == 1 : x.ESTADO == idEstados) &&
                        (idTipoMuestras ==0 ? 1==1 :x.ID_TIPO_MUESTRA==idTipoMuestras)) &&                        
                        (x.ID_PATOLOGO == idPatologo ||
                        idsClientes.Contains(x.ID_CLIENTE) ||
                        idsHospitales.Contains(x.ID_HOSPITAL.Value)))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString) &&
                        ((idEstados == PAT_EXAMENES.ESTADO_TODO ? 1 == 1 : x.ESTADO == idEstados) &&
                        (idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)) &&
                        (x.ID_PATOLOGO == idPatologo ||
                        idsClientes.Contains(x.ID_CLIENTE) ||
                        idsHospitales.Contains(x.ID_HOSPITAL.Value)))
                        .Count();
                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => ((idEstados == PAT_EXAMENES.ESTADO_TODO ? 1 == 1 : x.ESTADO == idEstados) &&
                        (idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)) &&
                        (x.ID_PATOLOGO == idPatologo || 
                        idsClientes.Contains(x.ID_CLIENTE)||
                        idsHospitales.Contains(x.ID_HOSPITAL.Value)))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => ((idEstados == PAT_EXAMENES.ESTADO_TODO ? 1 == 1 : x.ESTADO == idEstados) &&
                        (idTipoMuestras == 0 ? 1 == 1 : x.ID_TIPO_MUESTRA == idTipoMuestras)) &&
                        (x.ID_PATOLOGO == idPatologo || 
                        idsClientes.Contains(x.ID_CLIENTE) ||
                        idsHospitales.Contains(x.ID_HOSPITAL.Value)))
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    CLIENTE=_SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c=>c.ID==x.ID_CLIENTE).FirstOrDefault().NOMBRE,
                    x.DIAGNOSTICO_CLINICO,
                    x.HISTORIA_CLINICA,
                    x.TRATAMIENTO,
                    x.BIOPSIAS_PREVIAS,
                    x.ESTADO_PAGO,
                    x.PRECIO_BASE,
                    x.PRECIO_PAGO,
                    x.ID_METODOPAGO,
                    x.ID_ASEGURADORA,
                    x.PORCENTAJE_ASEGURADORA,
                    x.PAGO_ASEGURADORA,
                    x.PAGO_CLIENTE,
                    x.ESTADO,
                    x.ID_PATOLOGO,
                    HOSPITAL = x.ADM_HOSPITALES.NOMBRE,
                    TIPO_MUESTRA = x.PAT_TIPO_MUESTRA.NOMBRE,
                    PACIENTE = x.PAT_PACIENTES.NOMBRE,
                    PATOLOGO = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE,
                    x.CREADO_EN,
                    x.ES_POSITIVO,
                    x.EXPEDIENTE
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de examenes: " + e);
                throw new Exception("Error al obtener lista de examenes");
            }
        }


        public IQueryable<dynamic> GetExamenesColaboradores(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {

                List<VIEW_EXAMENES> lista = new List<VIEW_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID_EXAMEN" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;


                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {



                    lista = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                       .Where(x =>
                            x.ID_COLABORADOR == 0  &&
                            (x.CODIGO + " " + x.PACIENTE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                            .Where(x =>
                              x.ID_COLABORADOR == 0 &&
                            (x.CODIGO + " " + x.PACIENTE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                        .Where(x => x.ID_COLABORADOR == 0)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                          .Where(x => x.ID_COLABORADOR == 0)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID_EXAMEN,
                    x.CODIGO,
                    x.ID_CLIENTE,
                    x.CLIENTE,
                    x.PACIENTE,
                    x.ASEGURADORA,
                    x.PRECIO_BASE,
                    x.PRECIO_PAGO,
                    x.PAGO_CLIENTE,
                    x.PAGO_ASEGURADORA,
                    x.PORCENTAJE_ASEGURADORA,
                    x.CREADO_EN,                   
                    x.ACTUALIZADO_EN,
                    x.HOSPITAL
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener EXAMENES pendiente de asignar: " + e);
                throw new Exception("Error al obtener EXAMENES pendientes de asignar");
            }
        }

        public IQueryable<dynamic> GetExamenesAdmin(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {

                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;               

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE +" " +x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString) 
                        //&& x.ESTADO== PAT_EXAMENES.ESTADO_FINALIZADO
                        )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString) 
                        //&& x.ESTADO == PAT_EXAMENES.ESTADO_FINALIZADO
                        )
                        .Count();
                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        //.Where(x=> x.ESTADO== PAT_EXAMENES.ESTADO_FINALIZADO)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        //.Where(x => x.ESTADO == PAT_EXAMENES.ESTADO_FINALIZADO)
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    CLIENTE = _SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,
                    x.DIAGNOSTICO_CLINICO,
                    x.HISTORIA_CLINICA,
                    x.TRATAMIENTO,
                    x.BIOPSIAS_PREVIAS,
                    x.ESTADO_PAGO,
                    x.ID_ASEGURADORA,
                    x.PAGO_CLIENTE,
                    x.PAGO_ASEGURADORA,
                    x.PRECIO_PAGO,
                    x.PORCENTAJE_ASEGURADORA,
                    x.ESTADO,
                    x.ID_PATOLOGO,
                    HOSPITAL = x.ADM_HOSPITALES.NOMBRE,
                    TIPO_MUESTRA = x.PAT_TIPO_MUESTRA.NOMBRE,
                    PACIENTE = x.PAT_PACIENTES.NOMBRE,
                    PATOLOGO = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE,
                    x.CREADO_EN,
                    x.ES_POSITIVO,
                    x.EXPEDIENTE
                }).AsQueryable();

                return records;
            }

            catch (Exception e)
            {
                log.Error("Error al obtener EXAMENES: " + e);
                throw new Exception("Error al obtener EXAMENES");
            }
        }


        public IQueryable<dynamic> GetAsignacionesColaborador(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {

                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;             

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {

                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                       .Where(x =>
                            x.ESTADO_COLABORADOR == "EN RUTA" &&
                            x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                            .Where(x =>
                              x.ESTADO_COLABORADOR == "EN RUTA" &&
                              x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => x.ESTADO_COLABORADOR == "EN RUTA" && x.ID_COLABORADOR == user.ID_COLABORADOR)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(x => x.ESTADO_COLABORADOR == "EN RUTA" &&  x.ID_COLABORADOR == user.ID_COLABORADOR)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    CLIENTE = _SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,                                                           
                    x.ESTADO_PAGO,
                    x.ID_ASEGURADORA,
                    x.ESTADO,
                    x.ID_PATOLOGO,
                    x.PRECIO_PAGO,
                    x.PRECIO_BASE,
                    HOSPITAL = x.ADM_HOSPITALES.NOMBRE,
                    TIPO_MUESTRA = x.PAT_TIPO_MUESTRA.NOMBRE,
                    PACIENTE = x.PAT_PACIENTES.NOMBRE,
                    PATOLOGO = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE,
                    x.CREADO_EN,
                    x.FECHA_ASIGNACION,
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener EXAMENES Asignados: " + e);
                throw new Exception("Error al obtener EXAMENES Asignados");
            }
        }

        public IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
        {
            try
            {

                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {

                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                       .Where(x =>
                            x.ESTADO_COLABORADOR == "EN RUTA" &&
                            x.ID_ASIGNO == user.ID &&
                            (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                            .Where(x =>
                              x.ESTADO_COLABORADOR == "EN RUTA" &&
                              x.ID_ASIGNO == user.ID &&
                            (x.CODIGO + " " + x.PAT_PACIENTES.NOMBRE + " " + x.ADM_CLIENTES.NOMBRE).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x => x.ESTADO_COLABORADOR == "EN RUTA" && x.ID_ASIGNO == user.ID)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                          .Where(x => x.ESTADO_COLABORADOR == "EN RUTA" && x.ID_ASIGNO == user.ID)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.ID_HOSPITAL,
                    x.ID_TIPO_MUESTRA,
                    x.ID_CLIENTE,
                    CLIENTE = _SQLDBEntities.ADM_CLIENTES.AsNoTracking().Where(c => c.ID == x.ID_CLIENTE).FirstOrDefault().NOMBRE,
                    x.ESTADO_PAGO,
                    x.ID_ASEGURADORA,
                    x.ESTADO,
                    x.ID_PATOLOGO,
                    x.PRECIO_PAGO,
                    x.PRECIO_BASE,
                    x.PAGO_CLIENTE,
                    HOSPITAL = x.ADM_HOSPITALES.NOMBRE,
                    TIPO_MUESTRA = x.PAT_TIPO_MUESTRA.NOMBRE,
                    PACIENTE = x.PAT_PACIENTES.NOMBRE,
                    PATOLOGO = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking().Where(u => u.ID == x.ID_PATOLOGO).FirstOrDefault().NOMBRE,
                    COLABORADOR= _SQLDBEntities.ADM_COLABORADORES.AsNoTracking().Where(c=>c.ID==x.ID_COLABORADOR).FirstOrDefault().DESCRIPCION,
                    x.CREADO_EN,
                    x.FECHA_ASIGNACION
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener EXAMENES Asignados por usuario: " + e);
                throw new Exception("Error al obtener EXAMENES Asignados por usuario");
            }
        }


        public IQueryable<dynamic> GetMisAsignacionesSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null)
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
                            x.ESTADO_COLABORADOR == "ASIGNADO" &&
                            x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                            .Where(x =>
                              x.ESTADO_COLABORADOR == "ASIGNADO" &&
                              x.ID_COLABORADOR == user.ID_COLABORADOR &&
                            (x.SOLICITUD + " " + x.DESCRIPCION).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                        .Where(x => x.ESTADO_COLABORADOR == "ASIGNADO" && x.ID_COLABORADOR == user.ID_COLABORADOR)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_SOLICITUD.AsNoTracking()
                          .Where(x => x.ESTADO_COLABORADOR == "ASIGNADO" && x.ID_COLABORADOR == user.ID_COLABORADOR)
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
                    HOSPITAL = _SQLDBEntities.ADM_HOSPITALES.AsNoTracking().Where(h=>h.ID==x.ID_HOSPITAL).FirstOrDefault().NOMBRE,
                    TIPO_MUESTRA = _SQLDBEntities.PAT_TIPO_MUESTRA.AsNoTracking().Where(t=>t.ID==x.ID_TIPO_MUESTRA).FirstOrDefault().NOMBRE,
                    PACIENTE = _SQLDBEntities.PAT_PACIENTES.AsNoTracking().Where(p=>p.ID==x.ID_PACIENTE).FirstOrDefault().NOMBRE,
                    x.ID_COLABORADOR,
                    COLABORADOR = _SQLDBEntities.ADM_COLABORADORES.AsNoTracking().Where(c => c.ID == x.ID_COLABORADOR).FirstOrDefault().DESCRIPCION,
                    x.CREADO_EN,
                    x.DESCRIPCION,
                    x.FECHA_MUESTRA,
                    x.FECHA_ASIGNACION
                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener SOLICITUDES Asignadas por usuario: " + e);
                throw new Exception("Error al obtener SOLICITUDES Asignadas por usuario");
            }
        }

        public IQueryable<dynamic> GetCantidadExamenesPorTipo()
        {
            try
            {
                List<VIEW_DASH_EXAMEN_X_TIPO> lista = new List<VIEW_DASH_EXAMEN_X_TIPO>();

                lista = _SQLDBEntities.VIEW_DASH_EXAMEN_X_TIPO.AsNoTracking().ToList();
                  
                return lista.AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener CANTIDAD DE EXAMENES POR TIPO: " + e);
                throw new Exception("Error al obtener CANTIDAD DE EXAMENES POR TIPO");
            }
        }
    }
}
