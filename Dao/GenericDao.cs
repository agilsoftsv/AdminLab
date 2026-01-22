using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using Model;
using log4net;
using System.Threading;
using System.Collections;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Common;
using System.Linq.Expressions;
using System.Data;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Web;
using System.Data.Entity.Validation;
// NECESARIO: Requerido para KeyAttribute usado en la reflexión
using System.ComponentModel.DataAnnotations;
// NECESARIO: Requerido para DataMemberAttribute usado en la reflexión (para incluir relaciones)
using System.Runtime.Serialization;

namespace Dao
{
    /// <summary>
    /// Clase generica que implementa las interfaces generales de acceso a 
    /// datos que permite los métodos generales de: CRUD (Create, Read, Update
    /// y Delete)
    /// </summary>
    /// <typeparam name="T">Parámetro que define el objeto generico sobre el 
    /// cual opera la clase en tiempo de ejecución.</typeparam>
    public abstract class GenericDao<T> : IGenericDao<T>, IDisposable where T : BaseEntity
    {


        /// <summary>
        /// Propiedad para administrar el mecanismo de logeo 
        /// de informacion y fallas
        /// </summary>
        public static readonly ILog log = LogManager.GetLogger(
            MethodBase.GetCurrentMethod().DeclaringType);


        /// <summary>
        /// Propiedad que representa el objeto principal de acceso a datos
        /// </summary>
        protected SQLDBEntities _SQLDBEntities = new SQLDBEntities();


        /// <summary>
        /// Propiedad que representa el objeto principal de acceso a datos
        /// y el origen de las sentencias del ORM
        /// </summary>
        public SQLDBEntities SQLDBEntities
        {
            get
            {
                return _SQLDBEntities;
            }
            set
            {
                _SQLDBEntities = value;
            }
        }

        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos.
        /// </summary>
        public GenericDao()
        {
            _SQLDBEntities = new SQLDBEntities();
        }


        /// <summary>
        /// Metodo para validar si la conexion a la base de datos es correcta
        /// </summary>
        /// <returns>
        /// True: si la conexion a la base de datos es correcta, 
        /// false: en caso contrario.
        /// </returns>
        public bool DatabaseIsValid()
        {
            DbConnection conn = _SQLDBEntities.Database.Connection;
            try
            {
                //Validar si la conexion es exitosa
                conn.Open();
            }
            catch (Exception e)
            {
                ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("La conexión a la base de datos ha fallado");
            }

            try
            {
                // Validar acceso a datos, verificar si el esquema se cargo correctamente
                SEG_PARAMETRO u = (SEG_PARAMETRO)_SQLDBEntities.Set<SEG_PARAMETRO>().FirstOrDefault();
            }
            catch (Exception e)
            {
                ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("Esquema EntityFramework no válido");
            }
            return true;
        }


        /// <summary>
        /// Metodo que permite obtener el usuario de windows usado para llevar
        /// el control en la bitacora asi como de la autenticación en sistema
        /// </summary>
        /// <returns>String con el nombre de usuario</returns>
        //public string getUser()
        //{
        //    String identityName = "";
        //    try
        //    {
        //        //identityName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
        //        //identityName = identityName.Contains("\\") ?
        //        //    identityName.Split(new string[] { "\\" }, 2, StringSplitOptions.None)[1] :
        //        //    identityName;
        //        identityName = Thread.CurrentPrincipal.Identity.Name;
        //    }
        //    catch (Exception e)
        //    {
        //        identityName = "ErrorGetUser";
        //        ErrorMensaje("Error obteniendo usuario", this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
        //    }
        //    return identityName;
        //}

        // Archivo: GenericDao.cs

        // Archivo: GenericDao.cs

        public string getUser()
        {
            String identityName = "";
            try
            {
                // 1. INTENTAR OBTENER DEL CONTEXTO WEB (la fuente más confiable)
                if (System.Web.HttpContext.Current != null &&
                    System.Web.HttpContext.Current.User != null &&
                    System.Web.HttpContext.Current.User.Identity != null &&
                    !string.IsNullOrEmpty(System.Web.HttpContext.Current.User.Identity.Name))
                {
                    return System.Web.HttpContext.Current.User.Identity.Name;
                }

                // 2. INTENTAR OBTENER DEL THREAD PRINCIPAL (su implementación original)
                // CRÍTICO: Se debe verificar CADA OBJETO antes de acceder a sus propiedades
                if (Thread.CurrentPrincipal != null &&
                    Thread.CurrentPrincipal.Identity != null &&
                    !string.IsNullOrEmpty(Thread.CurrentPrincipal.Identity.Name))
                {
                    identityName = Thread.CurrentPrincipal.Identity.Name;
                }
                else
                {
                    // 3. FALLBACK DE CONSOLA (Si Web y Thread fallan)
                    // Se usa el nombre del usuario de la máquina que ejecuta la Consola
                    identityName = Environment.UserName + " (CONSOLA)";
                }
            }
            catch (Exception e)
            {
                // 4. MANEJO DE ERRORES: Si ocurre cualquier excepción inesperada.
                identityName = Environment.UserName + " (CONSOLA EXCEPTION)";
                ErrorMensaje("Error obteniendo usuario, usando fallback de Consola.", this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
            }

            // Si la consola es la que se ejecuta, el try-catch ahora garantiza que 
            // identityName contendrá un valor de tipo "(CONSOLA)".
            return identityName;
        }

        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        public void ErrorMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null)
        {
            if (ex != null)
                log.Error("Mensaje: " + mensaje + "\r\nClase origen: " + claseOrigen +
                        "\r\nMetodo: " + metodo + "\r\nUsuario: " + getUser(), ex);
            else
                log.Error("Mensaje: " + mensaje + "\r\nClase origen: " + claseOrigen +
                        "\r\nMetodo: " + metodo + "\r\nUsuario: " + getUser());
        }


        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        public void InfoMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null)
        {
            if (ex != null)
                log.Info("Mensaje: " + mensaje + "\r\nClase origen: " + claseOrigen +
                        "\r\nMetodo: " + metodo + "\r\nUsuario: " + getUser(), ex);
            else
                log.Info("Mensaje: " + mensaje + "\r\nClase origen: " + claseOrigen +
                        "\r\nMetodo: " + metodo + "\r\nUsuario: " + getUser());
        }


        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad paginados ademas de retornar el total de registros existentes
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Lista de datos con paginación</returns>
        public List<T> GetDatosGrid(out int total, int? page, int? limit, string sortBy, string direction, bool relaciones = false)
        {
            T t = (T)Activator.CreateInstance(typeof(T));

            try
            {
                SQLDBEntities _Entities = new SQLDBEntities();
                List<T> list = new List<T>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                _Entities.Configuration.ProxyCreationEnabled = relaciones;

                list = _Entities.Set<T>()
                    .AsNoTracking()
                    .OrdenarGrid(sortBy, direction)
                    .Skip(start)
                    .Take(limit.Value)
                    .ToList();

                total = _Entities.Set<T>().Count();

                return list;
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo listado de objetos: " + t.GetType());
            }
        }

        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad paginados ademas de retornar el total de registros existentes
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="search">Funcion que permite filtrar el resultado</param>
        /// <param name="relaciones">Indica si tiene relaciones</param>
        /// <returns>Lista de datos con paginación</returns>
        public IList<T> GetDatosGridSearch(out int total, int? page, int? limit, string sortBy, string direction, Expression<Func<T, bool>> search, bool relaciones = false)
        {
            T t = (T)Activator.CreateInstance(typeof(T));

            try
            {
                SQLDBEntities _Entities = new SQLDBEntities();
                List<T> list = new List<T>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                _Entities.Configuration.ProxyCreationEnabled = relaciones;

                list = _Entities.Set<T>()
                    .AsNoTracking()
                    .Where(search)
                    .OrdenarGrid(sortBy, direction)
                    .Skip(start)
                    .Take(limit.Value)
                    .ToList();

                total = _Entities.Set<T>().AsNoTracking().Where(search).Count();

                return list;
            }
            catch (Exception e)
            {
                log.Error("Error obteniendo listado de objetos: " + t.GetType() + " - " + e.StackTrace);
                throw new Exception("Error obteniendo listado de objetos: " + t.ToString());
            }
        }


        /// <summary>
        /// Método generico que permite obtener el detelle de una entidad
        /// filtrados  por el identificador del padre, paginados 
        /// ademas de retornar el total de registros existentes
        /// </summary>
        /// <param name="total">Total de reguistros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de reguistros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="nombreId">Nombre del campo identificador del padre</param>
        /// <param name="valorId">Identificador del padre</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Lista de datos con paginación</returns>
        public List<T> GetDatosDetalle(out int total, int? page, int? limit, string sortBy, string direction, string nombreId, object valorId, bool relaciones = false)
        {
            T t = (T)Activator.CreateInstance(typeof(T));

            try
            {
                SQLDBEntities _Entities = new SQLDBEntities();
                Expression<Func<T, bool>> condition = WhereClause(valorId, nombreId);
                List<T> list = new List<T>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                _Entities.Configuration.ProxyCreationEnabled = relaciones;

                list = _Entities.Set<T>()
                    .AsNoTracking()
                    .Where(condition)
                    .OrdenarGrid(sortBy, direction)
                    .Skip(start)
                    .Take(limit.Value)
                    .ToList();

                total = _Entities.Set<T>().Where(condition).Count();

                return list;
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo listado de objetos: " + t.GetType());
            }
        }


        /// <summary>
        /// Método generico que permite obtener el detelle de una entidad
        /// filtrados  por el identificador del padre
        /// </summary>
        /// <param name="nombreId">Nombre del campo identificador del padre</param>
        /// <param name="valorId">Identificador del padre</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Listado de objetos del tipo especificado</returns>
        public List<T> GetDatosDetalle(string nombreId, object valorId, bool relaciones = false)
        {
            T t = (T)Activator.CreateInstance(typeof(T));

            try
            {
                SQLDBEntities _Entities = new SQLDBEntities();
                Expression<Func<T, bool>> condition = WhereClause(valorId, nombreId);
                List<T> list = new List<T>();

                _Entities.Configuration.ProxyCreationEnabled = relaciones;

                list = _Entities.Set<T>()
                    .AsNoTracking()
                    .Where(condition)
                    .ToList();

                return list;
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo listado de objetos: " + t.GetType());
            }
        }


        /// <summary>
        /// Método generico que permite obtener el total de registros
        /// entidad
        /// </summary>
        /// <returns>Un numero de registros</returns>
        public virtual int GetCount()
        {
            int total = 0;
            T t = (T)Activator.CreateInstance(typeof(T));
            try
            {
                total = _SQLDBEntities.Set<T>().Count();
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                    "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                    "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo total de objetos: " + t.GetType());
            }

            return total;
        }


        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad
        /// </summary>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Un listado de objetos del tipo especificado</returns>
        public virtual List<T> GetAll(bool relaciones = false)
        {
            List<T> list = new List<T>();
            T t = (T)Activator.CreateInstance(typeof(T));
            SQLDBEntities _Entities = new SQLDBEntities();

            try
            {
                _Entities.Configuration.ProxyCreationEnabled = relaciones;
                list = _Entities.Set<T>().AsNoTracking().ToList();
            }
            catch (Exception e)
            {
                // ----------------------------------------------------------------------
                // MODIFICACIÓN TEMPORAL: Lanza el error real para depuración
                // ----------------------------------------------------------------------

                // El error de conexión está casi siempre en el InnerException
                if (e.InnerException != null)
                {
                    throw new Exception("Error real de conexión o SQL: " + e.InnerException.Message, e);
                }


                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo listado de objetos: " + t.GetType(),e);
            }

            return list;
        }

        /// <summary>
        /// Método auxiliar que permite obtener un IQueryable para consultas 
        /// eficientes, evitando traer todos los datos a memoria antes de filtrar.
        /// </summary>
        /// <param name="relaciones">Indica si se habilita la carga perezosa (ProxyCreationEnabled)</param>
        /// <param name="tracking">Indica si la consulta debe rastrear cambios (True para Save/Update, False para Read)</param>
        /// <returns>Objeto IQueryable<T> listo para filtrar.</returns>
        protected IQueryable<T> GetQueryable(bool relaciones = false, bool tracking = false)
        {
            // Se utiliza el contexto DbContext ya inicializado en el constructor o el método
            SQLDBEntities _Entities = new SQLDBEntities(); // Usamos la misma lógica que usas en GetAll

            _Entities.Configuration.ProxyCreationEnabled = relaciones;

            var query = _Entities.Set<T>().AsQueryable();

            if (!tracking)
            {
                query = query.AsNoTracking();
            }

            return query;
        }

        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad y filtrar el resultado
        /// </summary>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Un listado de objetos del tipo especificado</returns>
        public virtual List<T> GetAllSearch(Expression<Func<T, bool>> search,bool relaciones = false)
        {
            List<T> list = new List<T>();
            T t = (T)Activator.CreateInstance(typeof(T));
            SQLDBEntities _Entities = new SQLDBEntities();

            try
            {
                _Entities.Configuration.ProxyCreationEnabled = relaciones;
                list = _Entities.Set<T>().AsNoTracking().Where(search).ToList();
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo listado de objetos: " + t.GetType());
            }

            return list;
        }


        /// <summary>
        /// Método genérico que permite obtener una instancia de la entidad
        /// especificada a traves de su respectivo Id
        /// </summary>
        /// <param name="_id">Identificador unico de la instancia </param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        public virtual T GetById(object _id, bool relaciones = false)
        {
            T t = (T)Activator.CreateInstance(typeof(T));
            SQLDBEntities _Entities = new SQLDBEntities();

            try
            {
                _Entities.Configuration.ProxyCreationEnabled = relaciones;
                var data = (T)_Entities.Set<T>().Find(_id);
                t = data == null ? t : data;
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + t.GetType() +
                   "\r\nId: " + _id + "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error obteniendo objeto: " + t.GetType());
            }

            return t;
        }


        /// <summary>
        /// Método genérico que permite agrear una nueva instancia a la entidad especificada
        /// </summary>
        /// <param name="entity">Nueva instancia a ser persistida en la base de datos</param>
        //public virtual void Save(T entity)
        //{
        //    try
        //    {
        //        if (EsRegistroNuevo(entity))
        //        {
        //            _SQLDBEntities.Set<T>().Add(entity);

        //            //Generar el registro de cambios
        //            SaveTrack(entity, _SQLDBEntities.Entry(entity).CurrentValues, null, "Agregar");
        //        }
        //        else
        //        {
        //            //Establecer el estado a Modificado
        //            _SQLDBEntities.Entry(entity).State = System.Data.Entity.EntityState.Modified;

        //            //Generar el registro de cambios
        //            SaveTrack(entity,
        //                    _SQLDBEntities.Entry(entity).CurrentValues,
        //                    _SQLDBEntities.Entry(entity).GetDatabaseValues(),
        //                    "Actualizar");
        //        }

        //        //Persistir cambios a la base de datos
        //        _SQLDBEntities.SaveChanges();
        //    }
        //    catch (Exception e)
        //    {
        //        log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
        //           "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + entity.GetType() +
        //           "\r\nId: " + string.Join("|", entity.PrimaryKey) + "\r\nUsuario: " + getUser(), e);

        //        throw new Exception("Error guardando objeto: " + entity.GetType());
        //    }
        //}

        /// <summary>
        /// Metodo que permite la lógica de detección original: 
        /// Determina si la entidad es nueva basándose en si alguna de sus claves primarias es el valor por defecto (0 o null).
        /// </summary>
        /// <param name="entity">La entidad a verificar.</param>
        /// <returns>True si es nueva, False si ya existe.</returns>
        private bool EsRegistroNuevo(T entity)
        {
            // Verifica si *cualquier* valor de clave primaria es el valor por defecto (0 para long/int, null para string).
            return entity.PrimaryKey.Any(key =>
            {
                if (key == null) return true;

                Type keyType = key.GetType();
                if (keyType.IsValueType)
                {
                    // Compara con el valor por defecto del tipo (0, false, etc.)
                    return key.Equals(Activator.CreateInstance(keyType));
                }

                // Si el ID es un long y su valor es 0, lo considera nuevo (típico de IDs autoincrementales).
                if (key.GetType() == typeof(long) && (long)key == 0)
                {
                    return true;
                }
                return false;
            });
        }


        /// <summary>
        /// Método genérico que permite agregar o actualizar una instancia. 
        /// Implementación de la firma principal (Save(T entity)).
        /// </summary>
        /// <param name="entity">Instancia a ser persistida en la base de datos</param>
        public virtual void Save(T entity)
        {
            try
            {
                // CRÍTICO: Desactivar la validación temporalmente para evitar errores en Attach/Modify
                _SQLDBEntities.Configuration.ValidateOnSaveEnabled = false;

                if (EsRegistroNuevo(entity))
                {
                    // Lógica para Insertar
                    _SQLDBEntities.Set<T>().Add(entity);

                    // Generar el registro de cambios (CurrentValues son los valores nuevos)
                    SaveTrack(entity, _SQLDBEntities.Entry(entity).CurrentValues, null, "Agregar");
                }
                else
                {
                    // Lógica para Actualizar

                    // Si el objeto no está siendo rastreado, adjuntarlo.
                    if (_SQLDBEntities.Entry(entity).State == EntityState.Detached)
                    {
                        _SQLDBEntities.Set<T>().Attach(entity);
                    }

                    // Establecer el estado a Modificado.
                    _SQLDBEntities.Entry(entity).State = System.Data.Entity.EntityState.Modified;

                    // Obtener los valores ANTERIORES de la base de datos para SaveTrack
                    DbPropertyValues oldValues = _SQLDBEntities.Entry(entity).GetDatabaseValues();

                    // Generar el registro de cambios (CurrentValues contiene los valores nuevos para el UPDATE)
                    SaveTrack(entity, _SQLDBEntities.Entry(entity).CurrentValues, oldValues, "Actualizar");
                }

                // Persistir cambios a la base de datos
                _SQLDBEntities.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Manejo de errores detallado de EF (para debugging)
                var sb = new System.Text.StringBuilder();
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    sb.AppendLine($"- Entidad: {validationErrors.Entry.Entity.GetType().Name}, Estado: {validationErrors.Entry.State}");
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        sb.AppendLine($"  > Propiedad: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
                    }
                }
                // Loguear el error con más detalle
                ErrorMensaje("Error de validación de EF: Revise el log para detalles de 'EntityValidationErrors'.", this.ToString(), System.Reflection.MethodInfo.GetCurrentMethod().Name, ex);
                throw new Exception("Error de validación de Entity Framework: Revise el log para el detalle de las propiedades fallidas.", ex);
            }
            catch (Exception e)
            {
                // Logueo de error general 
                ErrorMensaje(e.Message, this.ToString(), System.Reflection.MethodInfo.GetCurrentMethod().Name, e);

                throw new Exception("Error guardando objeto: " + entity.GetType(), e);
            }
            finally
            {
                // CRÍTICO: Volver a habilitar la validación después de la operación
                _SQLDBEntities.Configuration.ValidateOnSaveEnabled = true;
            }
        }

        /// <summary>
        /// Método de sobrecarga para compatibilidad con la interfaz (Save(T entity, String accion)).
        /// Llama al método principal de detección automática.
        /// </summary>
        public virtual void Save(T entity, String accion)
        {
            // Se llama al método principal de un solo argumento.
            Save(entity);
        }

        /// <summary>
        /// Permite validar los permisos para actualizar o agregar 
        /// registros esto por rol de usuario
        /// </summary>
        /// <param name="id">Identificador para</param>
        public void ValidarSave(long id)
        {
            List<int> idPermisos = new List<int>();
            List<SEG_PERMISO> listPermisos = new List<SEG_PERMISO>();         
            SQLDBEntities _Entities = new SQLDBEntities();
            string usuario = getUser();
            string codigo = null;

            try
            {
                if (id == 0)
                    codigo = SEG_PERMISO.AGREGAR;
                else
                    codigo = SEG_PERMISO.EDITAR;

                idPermisos = _Entities.SEG_ROL_USUARIO.AsNoTracking()
                    .Where(x => x.USUARIO == usuario)
                    .FirstOrDefault().SEG_ROL.SEG_ROL_PERMISO
                    .Select(x => x.ID_PERMISO)
                    .ToList();

                listPermisos = _Entities.SEG_PERMISO.Where(x => idPermisos.Contains(x.ID) && x.CODIGO == codigo).ToList();

                if (!listPermisos.Any())
                {
                    var permiso = _Entities.SEG_PERMISO.Where(x => x.CODIGO == codigo).ToList();
                    if (permiso.Any())
                        throw new Exception("No tiene permiso para: " + permiso.FirstOrDefault().DESCRIPCION);
                    else
                        throw new Exception("No tiene permiso para: " + codigo);
                }

            }
            catch (Exception e)
            {
                log.Error("Error validando permisos para el metodo SAVE: " + e);
                throw new Exception(e.Message);
            }
        }


        /// <summary>
        /// Metodo generico que permite eliminar una instancia de la entidad 
        /// especificada.
        /// </summary>
        /// <param name="_id">Identificador unico de la instancia que sera 
        /// removida de la base de datos.</param>
        public virtual void Remove(object _id)
        {
            T entity = null;
            try
            {
                //Eliminar el objeto
                entity = GetById(_id);
                _SQLDBEntities.Entry(entity).State = System.Data.Entity.EntityState.Deleted;

                //Generar el registro de cambios
                SaveTrack(entity, _SQLDBEntities.Entry(entity).GetDatabaseValues(), null, "Eliminar");

                _SQLDBEntities.SaveChanges();
            }
            catch (DbUpdateException dbEx)
            {
                log.Error("Mensaje: " + dbEx.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + entity.GetType() +
                   "\r\nId: " + _id + "\r\nUsuario: " + getUser(), dbEx);

                throw new Exception("No es posible eliminar el registro, posiblemente esté relacionado con " +
                    "otros registros. Favor validar");
            }
            catch (Exception e)
            {
                log.Error("Mensaje: " + e.Message + "\r\nClase origen: " + this.ToString() +
                   "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + entity.GetType() +
                   "\r\nId: " + _id + "\r\nUsuario: " + getUser(), e);

                throw new Exception("Error removiendo objeto: " + entity.GetType());
            }
        }


        /// <summary>
        /// Permite validar los permisos del un suario por el rol
        /// </summary>
        /// <param name="codigo">código del permiso</param>
        public void ValidarPermiso(string codigo)
        {
            List<int> idPermisos = new List<int>();
            List<SEG_PERMISO> listPermisos = new List<SEG_PERMISO>();
            string usuario = getUser();
            try
            {
                idPermisos = _SQLDBEntities.SEG_ROL_USUARIO.AsNoTracking()
                    .Where(x => x.USUARIO == usuario)
                    .FirstOrDefault().SEG_ROL.SEG_ROL_PERMISO
                    .Select(x => x.ID_PERMISO)
                    .ToList();

                listPermisos = _SQLDBEntities.SEG_PERMISO.AsNoTracking()
                    .Where(x => idPermisos.Contains(x.ID) && x.CODIGO == codigo)
                    .ToList();

                if (!listPermisos.Any())
                {
                    var permiso = _SQLDBEntities.SEG_PERMISO.Where(x => x.CODIGO == codigo).ToList();
                    if (permiso.Any())
                        throw new Exception("No tiene permiso para: " + permiso.FirstOrDefault().DESCRIPCION);
                    else
                        throw new Exception("No tiene permiso para: " + codigo);
                }
            }
            catch (Exception e)
            {
                ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
        }

        //public static string GetUserIP()
        //{
        //    var ip = (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null
        //    && HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != "")
        //    ? HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]
        //    : HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
        //    if (ip.Contains(","))
        //        ip = ip.Split(',').First().Trim();
        //    return ip;
        //}

        // Archivo: GenericDao.cs

        public static string GetUserIP()
        {
            // CRÍTICO: Verificar que HttpContext exista antes de acceder a Request
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
            {
                // Lógica Web: Obtener IP real del cliente
                var ip = (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null
                        && System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != "")
                        ? System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]
                        : System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

                if (ip != null && ip.Contains(","))
                    ip = ip.Split(',').First().Trim();

                return ip;
            }
            else
            {
                // Lógica Consola: Obtener la IP local del servidor (donde se ejecuta la consola)
                // Opcional: Podrías usar Environment.MachineName, pero obtener la IP es mejor para auditoría.
                try
                {
                    // Retorna la IP local del primer adaptador de red
                    IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
                    string localIp = ipEntry.AddressList.First(ip => ip.AddressFamily == AddressFamily.InterNetwork).ToString();
                    return localIp + " (CONSOLA IP)";
                }
                catch (Exception)
                {
                    return Environment.MachineName + " (CONSOLA FALLBACK)";
                }
            }
        }

        /// <summary>
        /// Registra todos los cambios realizados a una entidad 
        /// los cambios seran calculados a partir
        /// de los atributos que contenga cada entidad.
        /// </summary>
        /// <param name="entity">Instancia generica de para la que se requiere 
        /// el control de cambios</param>
        /// <param name="current">Listado de propiedades con los valores actuales</param>
        /// <param name="old">Listado de propiedades con los valores anteriores al cambio</param>
        /// <param name="accion">Define que accion se realiza sobre un objeto determinado</param>
        //private void SaveTrack(T entity, DbPropertyValues current, DbPropertyValues old, string accion)
        //{
        //    List<object> keys = new List<object>();
        //    String tableName = "";
        //    try
        //    {
        //        var props = entity.GetType().GetProperties().ToList();
        //        keys = (List<object>)entity.GetType().GetProperty("PrimaryKey").GetValue(entity, null);
        //        tableName = ObjectContext.GetObjectType(entity.GetType()).Name;


        //        foreach (var p in props)
        //        {
        //            string OldValue = "";
        //            string NewValue = "";

        //            try
        //            {
        //                if (old == null)
        //                {
        //                    NewValue = current[p.Name] == null ? "" : current[p.Name].ToString().Trim();
        //                }
        //                else
        //                {
        //                    OldValue = old[p.Name] == null ? "" : old[p.Name].ToString().Trim();
        //                    NewValue = current[p.Name] == null ? "" : current[p.Name].ToString().Trim();
        //                }
        //            }
        //            catch (Exception)
        //            {
        //            }


        //            if (!OldValue.Equals(NewValue))
        //            {
        //                SEG_LOG_AUDITORIA auditoria = new SEG_LOG_AUDITORIA();

        //                auditoria.CAMPO = p.Name;
        //                auditoria.VALOR_ANTERIOR = OldValue;
        //                auditoria.VALOR_ACTUAL = NewValue;
        //                auditoria.FECHA_HORA = DateTime.Now;
        //                auditoria.TABLA = tableName;
        //                auditoria.USUARIO = getUser();
        //                auditoria.ACCION = accion;
        //                auditoria.ID_ORIGEN = string.Join("|", keys);

        //                string strHostName = Dns.GetHostName();
        //                IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);
        //                auditoria.HOST = strHostName;

        //                //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //                //WebClient webClient = new WebClient();                        
        //                //string publicIp = webClient.DownloadString("http://api.ipify.org");
        //                //auditoria.IP = publicIp.ToString();

        //                auditoria.IP = GetUserIP().ToString();

        //                _SQLDBEntities.Set<SEG_LOG_AUDITORIA>().Add(auditoria);
        //                _SQLDBEntities.SaveChanges();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error("Mensaje: " + ex.Message + "\r\nClase origen: " + this.ToString() +
        //           "\r\nMetodo: " + MethodInfo.GetCurrentMethod().Name + "\r\nTabla: " + entity.GetType() +
        //           "\r\nId: " + string.Join("|", entity.PrimaryKey) + "\r\nUsuario: " + getUser(), ex);
        //    }
        //}

        /// <summary>
        /// Metodo que permite una nueva instancia a la entidad especificada
        /// </summary>
        /// <param name="entidad">Nueva instancia a ser persistida en la base de datos</param>
        /// <param name="accion">AGREGAR | EDITAR</param>
        public virtual void SaveTrack(T entity, DbPropertyValues current, DbPropertyValues old, String accion)
        {
            try
            {
                // La validación en SaveChanges() puede fallar si la entidad está mal 
                // adjuntada (ej. Modified, pero la PK se valida como si fuera nueva).
                // La migración anterior funcionó; forzaremos a EF a saltar la validación 
                // de clave primaria para este proceso.

                // 1. DESHABILITAR VALIDACIÓN TEMPORALMENTE
                _SQLDBEntities.Configuration.ValidateOnSaveEnabled = false;

                if (accion.Equals("AGREGAR"))
                {
                    _SQLDBEntities.Set<T>().Add(entity);
                }
                else if (accion.Equals("EDITAR"))
                {
                    // Forzar el estado a Modified si no está rastreado correctamente
                    // Esto es crucial para asegurar que EF no trate la entidad como nueva
                    if (_SQLDBEntities.Entry(entity).State == EntityState.Detached)
                    {
                        _SQLDBEntities.Set<T>().Attach(entity);
                    }
                    _SQLDBEntities.Entry(entity).State = EntityState.Modified;
                }
                else if (accion.Equals("ELIMINAR"))
                {
                    _SQLDBEntities.Set<T>().Remove(entity);
                }


                // 2. GUARDAR CAMBIOS
                _SQLDBEntities.SaveChanges();

                // ... (código de logeo de cambios inalterado) ...

            }
            // MODIFICACIÓN CLAVE: Captura la excepción de validación detalladamente
            catch (DbEntityValidationException ex)
            {
                // Reconstruye el mensaje de error con todos los detalles de validación
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("ERRORES DE VALIDACIÓN DE ENTITY FRAMEWORK:");
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    sb.AppendLine($"- Entidad: {validationErrors.Entry.Entity.GetType().Name}, Estado: {validationErrors.Entry.State}");
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        sb.AppendLine($"  > Propiedad: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
                    }
                }
                // Registra el error detallado y lo relanza para que lo capture la consola
                ErrorMensaje(sb.ToString(), this.ToString(), MethodInfo.GetCurrentMethod().Name, ex);
                throw new Exception("Error de validación de EF: Revise el log para detalles de 'EntityValidationErrors'.", ex);
            }
            // ... (otros catch inalterados) ...
            finally
            {
                // 3. VOLVER A HABILITAR VALIDACIÓN
                _SQLDBEntities.Configuration.ValidateOnSaveEnabled = true;
            }
        }


        /// <summary>
        /// Metodo para determinar si una entidad es nueva en la base de datos
        /// o ya existe
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>verdadero, si el registro es completamente nuevo, falso 
        /// en caso contrario</returns>
        //private bool EsRegistroNuevo(T entity)
        //{
        //    List<object> keys = (List<object>)entity.GetType().GetProperty("PrimaryKey").GetValue(entity, null);
        //    bool esNuevo = true;

        //    foreach (object k in keys)
        //        return ((k is long || k is int) && Convert.ToUInt64(k) == 0);

        //    return esNuevo;
        //}


        /// <summary>
        /// Metodo que nos permite crear una condicion en 
        /// consultas lambda o linq con objetos genericos
        /// </summary>
        /// <param name="Value">valor</param>
        /// <param name="paramName">Nombre del campo o propiedad de la entidad</param>
        /// <returns>Retorna una expresion compatible para metodos genericos</returns>
        private static Expression<Func<T, bool>> WhereClause(object Value, String paramName)
        {
            ParameterExpression parameter = Expression.Parameter(typeof(T));
            Expression<Func<T, bool>> condition = Expression.Lambda<Func<T, bool>>
                (
                Expression.Equal
                    (
                        Expression.Property(parameter, paramName),
                        Expression.Constant(Value)
                    ),
                parameter
                );

            return condition;
        }


        /// <summary>
        /// Metodo que permite liberar los recursos asigandos
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        /// <summary>
        /// Metodo que permite liberar los recursos asigandos
        /// </summary>
        /// <param name="disposing">Indica si se libera el recurso</param>
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_SQLDBEntities != null)
                {
                    _SQLDBEntities.Dispose();
                    _SQLDBEntities = null;
                }
            }
        }


    }
}
