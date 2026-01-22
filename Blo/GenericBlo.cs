using Dao;
using log4net;
using Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Transactions;
using System.Web;


namespace Blo
{
    /// <summary>
    /// Clase Base para la logica del negocio (Business Logic Layer - BLL) que 
    /// implementa las interfaces generales de acceso a la logica del negocio, 
    /// permitiendo los métodos generales de: CRUD (Create, Read, Update y Delete).
    /// Implementa el control de transacciones a nivel de servicios con
    /// el objetivo de mantener la integridad de las diferentes acciones
    /// de persistencia.
    /// </summary>
    /// <typeparam name="T">Parámetro que define el objeto generico sobre el 
    /// cual opera la clase en tiempo de ejecución.</typeparam>
    public abstract class GenericBlo<T> : IGenericBlo<T> where T : BaseEntity
    {


        /// <summary>
        /// Propiedad para administrar el mecanismo de logeo 
        /// de informacion y fallas
        /// </summary>
        public static readonly ILog log = LogManager.GetLogger(
            MethodBase.GetCurrentMethod().DeclaringType);


        /// <summary>
        /// Propiedad que representa el objeto principal de acceso a datos.
        /// </summary>
        public IGenericDao<T> _dao;


        /// <summary>
        /// Constructor que permite la inyección de dependencias en lo 
        /// referente al acceso a datos
        /// </summary>
        /// <param name="dao">Objeto de acceso a datos que se inyecta al
        /// instanciarse la clase</param>
        public GenericBlo(IGenericDao<T> dao)
        {
            _dao = dao;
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
            bool isValid = false;
            try
            {
                isValid = _dao.DatabaseIsValid();
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
            return true;
        }

        /// <summary>
        /// Metodo que permite obtener el usuario de windows usado para llevar
        /// el control en la bitacora asi como de la autenticación en sistema
        /// </summary>
        /// <returns>String con el nombre de usuario</returns>
        public string getUser()
        {
            return _dao.getUser(); ;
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
            _dao.ErrorMensaje(mensaje, claseOrigen, metodo, ex);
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
            _dao.InfoMensaje(mensaje, claseOrigen, metodo, ex);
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
            try
            {
                return _dao.GetDatosGrid(out total, page, limit, sortBy, direction, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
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
        public  IList<T> GetDatosGridSearch(out int total, int? page, int? limit, string sortBy, string direction, Expression<Func<T, bool>> search, bool relaciones = false)
        {
            try
            {
                return _dao.GetDatosGridSearch(out total, page, limit, sortBy, direction, search, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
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
            try
            {
                return _dao.GetDatosDetalle(out total, page, limit, sortBy, direction, nombreId, valorId, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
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
            try
            {
                return _dao.GetDatosDetalle(nombreId, valorId, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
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
            try
            {
                total = _dao.GetCount();
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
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
            try
            {
                return _dao.GetAll(relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
        }

        /// <summary>
        /// Método generico que permite obtener todos los elementos de una 
        /// entidad y filtrar el resultado
        /// </summary>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        /// <returns>Un listado de objetos del tipo especificado</returns>
        public virtual List<T> GetAllSearch(Expression<Func<T, bool>> search, bool relaciones = false)
        {
            try
            {
                return _dao.GetAllSearch(search, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
        }

        /// <summary>
        /// Método genérico que permite obtener una instancia de la entidad
        /// especificada a traves de su respectivo Id
        /// </summary>
        /// <param name="_id">Identificador unico de la instancia</param>
        /// <param name="relaciones">Indica si la lista incliye las relaciones</param>
        public virtual T GetById(object _id, bool relaciones = false)
        {
            try
            {
                return _dao.GetById(_id, relaciones);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
        }


        /// <summary>
        /// Método genérico que permite agrear una nueva instancia a la entidad especificada
        /// </summary>
        /// <param name="entity">Nueva instancia a ser persistida en la base de datos</param>
        public virtual void Save(T entity)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    _dao.Save(entity);
                    scope.Complete();
                }
                catch (Exception e)
                {
                    _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                    throw new Exception(e.Message);
                }
            }
        }


        /// <summary>
        /// Permite validar los permisos para actualizar o agregar 
        /// registros esto por rol de usuario
        /// </summary>
        /// <param name="id">Identificador para</param>
        public void ValidarSave(long id)
        {
            try
            {
                _dao.ValidarSave(id);

            }
            catch (Exception e)
            {
                log.Error(e);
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
            using (var scope = new TransactionScope(TransactionScopeOption.Required))
            {
                try
                {
                    _dao.Remove(_id);
                    scope.Complete();
                }
                catch (Exception e)
                {
                    _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                    throw new Exception(e.Message);
                }
            }
        }


        /// <summary>
        /// Permite validar los permisos del un suario por el rol
        /// </summary>
        /// <param name="codigo">código del permiso</param>
        public void ValidarPermiso(string codigo)
        {
            try
            {
                _dao.ValidarPermiso(codigo);
            }
            catch (Exception e)
            {
                _dao.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception(e.Message);
            }
        }


        /// <summary>
        /// Metodo que permite convertir un numero en letras
        /// </summary>
        /// <param name="value">valor numerico</param>
        /// <returns>string con la cantidad en letras</returns>
        public string NumberToText(decimal value)
        {
            string Num2Text = "";
            decimal decimales = value;

            value = Math.Truncate(value);
            if (value == 0) Num2Text = "CERO";
            else if (value == 1) Num2Text = "UNO";
            else if (value == 2) Num2Text = "DOS";
            else if (value == 3) Num2Text = "TRES";
            else if (value == 4) Num2Text = "CUATRO";
            else if (value == 5) Num2Text = "CINCO";
            else if (value == 6) Num2Text = "SEIS";
            else if (value == 7) Num2Text = "SIETE";
            else if (value == 8) Num2Text = "OCHO";
            else if (value == 9) Num2Text = "NUEVE";
            else if (value == 10) Num2Text = "DIEZ";
            else if (value == 11) Num2Text = "ONCE";
            else if (value == 12) Num2Text = "DOCE";
            else if (value == 13) Num2Text = "TRECE";
            else if (value == 14) Num2Text = "CATORCE";
            else if (value == 15) Num2Text = "QUINCE";
            else if (value < 20) Num2Text = "DIECI" + NumberToText(value - 10);
            else if (value == 20) Num2Text = "VEINTE";
            else if (value < 30) Num2Text = "VEINTI" + NumberToText(value - 20);
            else if (value == 30) Num2Text = "TREINTA";
            else if (value == 40) Num2Text = "CUARENTA";
            else if (value == 50) Num2Text = "CINCUENTA";
            else if (value == 60) Num2Text = "SESENTA";
            else if (value == 70) Num2Text = "SETENTA";
            else if (value == 80) Num2Text = "OCHENTA";
            else if (value == 90) Num2Text = "NOVENTA";
            else if (value < 100) Num2Text = NumberToText(Math.Truncate(value / 10) * 10) + " Y " + NumberToText(value % 10);
            else if (value == 100) Num2Text = "CIEN";
            else if (value < 200) Num2Text = "CIENTO " + NumberToText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = NumberToText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) Num2Text = "QUINIENTOS";
            else if (value == 700) Num2Text = "SETECIENTOS";
            else if (value == 900) Num2Text = "NOVECIENTOS";
            else if (value < 1000) Num2Text = NumberToText(Math.Truncate(value / 100) * 100) + " " + NumberToText(value % 100);
            else if (value == 1000) Num2Text = "MIL";
            else if (value < 2000) Num2Text = "MIL " + NumberToText(value % 1000);
            else if (value < 1000000)
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) Num2Text = Num2Text + " " + NumberToText(value % 1000);
            }

            else if (value == 1000000) Num2Text = "UN MILLON";
            else if (value < 2000000) Num2Text = "UN MILLON " + NumberToText(value % 1000000);
            else if (value < 1000000000000)
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + NumberToText(value - Math.Truncate(value / 1000000) * 1000000);
            }

            else if (value == 1000000000000) Num2Text = "UN BILLON";
            else if (value < 2000000000000) Num2Text = "UN BILLON " + NumberToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

            else
            {
                Num2Text = NumberToText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + NumberToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }

            return Num2Text;
        }


        public string GetDecimal(decimal num)
        {
            string input_decimal_number = num.ToString("F2");
            string decimal_places = string.Empty;
            var regex = new System.Text.RegularExpressions.Regex("(?<=[\\.])[0-9]+");

            if (regex.IsMatch(input_decimal_number))
                decimal_places = regex.Match(input_decimal_number).Value;
               
            return " " + decimal_places + "/100 DOLARES" ;
        }

    }
}

