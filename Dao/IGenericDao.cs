using System.Collections.Generic;
using Model;
using System.Collections;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.Entity;

namespace Dao
{
    /// <summary>
    /// Interface generica que expone los metodos generales de acceso a datos
    /// que permite los métodos generales de: CRUD (Create, Read, Update
    /// y Delete).
    /// </summary>
    /// <typeparam name="T">Parámetro que define el objeto generico sobre el 
    /// cual opera la clase en tiempo de ejecución.</typeparam>
    public interface IGenericDao<T> where T : BaseEntity
    {


        /// <summary>
        /// Metodo para validar si la conexion a la base de datos es correcta
        /// </summary>
        /// <returns>
        /// True: si la conexion a la base de datos es correcta, 
        /// false: en caso contrario.
        /// </returns>
        bool DatabaseIsValid();


        /// <summary>
        /// Metodo que permite obtener el usuario de windows usado para llevar
        /// el control en la bitacora asi como de la autenticación en sistema
        /// </summary>
        /// <returns>String con el nombre de usuario</returns>
        string getUser();


        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        void ErrorMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null);


        /// <summary>
        /// Metodo que permite el seguimiento de fallas producidas en el sistema
        /// </summary>
        /// <param name="mensaje">Mensaje que se registra</param>
        /// <param name="claseOrigen">Nombre de la clase donde se origina el error</param>
        /// <param name="metodo">Nombre del metodo en donde se produce el error</param>
        /// <param name="ex">Exception</param>
        void InfoMensaje(string mensaje, string claseOrigen, string metodo, Exception ex = null);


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
        List<T> GetDatosGrid(out int total, int? page, int? limit, string sortBy, string direction, bool relaciones = false);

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
        IList<T> GetDatosGridSearch(out int total, int? page, int? limit, string sortBy, string direction, Expression<Func<T, bool>> search, bool relaciones = false);

        /// <summary>
        /// Método generico que permite obtener el detelle de una entidad
        /// filtrados por el identificador del padre, paginados 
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
        List<T> GetDatosDetalle(out int total, int? page, int? limit, string sortBy, string direction, string nombreId, object valorId, bool relaciones = false);


        /// <summary>
        /// Método generico que permite obtener el detelle de una entidad
        /// filtrados por el identificador del padre
        /// </summary>
        /// <param name="nombreId">Nombre del campo identificador del padre</param>
        /// <param name="valorId">Identificador del padre</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Listado de objetos del tipo especificado</returns>
        List<T> GetDatosDetalle(string nombreId, object valorId, bool relaciones = false);


        /// <summary>
        /// Método generico que permite obtener el total de registros
        /// entidad
        /// </summary>
        /// <returns>Un numero de registros</returns>
        int GetCount();


        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad
        /// </summary>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Un listado de objetos del tipo especificado</returns>
        List<T> GetAll(bool relaciones = false);


        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad y filtrar el resultado
        /// </summary>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Un listado de objetos del tipo especificado</returns>
        List<T> GetAllSearch(Expression<Func<T, bool>> search, bool relaciones = false);


        /// <summary>
        /// Método genérico que permite obtener una instancia de la entidad
        /// especificada a traves de su respectivo Id
        /// </summary>
        /// <param name="_id">Identificador unico de la instancia</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        T GetById(object _id, bool relaciones = false);

        /// <summary>
        /// Permite validar los permisos para actualizar o agregar 
        /// registros esto por rol de usuario
        /// </summary>
        /// <param name="id">Identificador para</param>
        void ValidarSave(long id);


        /// <summary>
        /// Método genérico que permite agrear o actualizar una instancia.
        /// Firma principal requerida. La detección de Insert/Update se maneja internamente.
        /// </summary>
        /// <param name="entity">Instancia a ser persistida en la base de datos</param>
        void Save(T entity);


        /// <summary>
        /// Método genérico que permite agrear o actualizar una instancia.
        /// Firma secundaria para compatibilidad o uso explícito de acción.
        /// </summary>
        /// <param name="entity">Instancia a ser persistida en la base de datos</param>
        /// <param name="accion">AGREGAR | EDITAR</param>
        void Save(T entity, String accion);


        /// <summary>
        /// Metodo que permite una nueva instancia a la entidad especificada
        /// con seguimiento de propiedades modificadas.
        /// </summary>
        /// <param name="entity">Entidad</param>
        /// <param name="current">Valores actuales de las propiedades</param>
        /// <param name="old">Valores anteriores de las propiedades</param>
        /// <param name="accion">AGREGAR | EDITAR | ELIMINAR</param>
        void SaveTrack(T entity, DbPropertyValues current, DbPropertyValues old, String accion);

        /// <summary>
        /// Metodo generico que permite eliminar una instancia de la entidad 
        /// especificada.
        /// </summary>
        /// <param name="_id">Identificador unico de la instancia que sera 
        /// removida de la base de datos.</param>
        void Remove(object _id);


        /// <summary>
        /// Permite validar los permisos del un suario por el rol
        /// </summary>
        /// <param name="codigo">código del permiso</param>
        void ValidarPermiso(string codigo);

    }
}