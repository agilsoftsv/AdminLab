using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Drawing;
using ZXing;

namespace Dao.Administracion
{
    public class ClientesDao : GenericDao<ADM_CLIENTES>, IClientesDao
    {

        /// <summary>
        /// Metodo que permite obtener una lista de Clientes.
        /// Ademas realiza la paginación de los datos, permite buscar por 
        /// todas las columnas.
        /// </summary>
        /// <param name="total">Total de registros</param>
        /// <param name="page">Numero de pagina</param>
        /// <param name="limit">Top de registros a mostrar</param>
        /// <param name="sortBy">Nombre del campo a ordenar</param>
        /// <param name="direction">Indica el tipo de orden (asc,desc)</param>
        /// <param name="searchString">Permite buscar por todos los campos</param>
        /// <returns>Lista de oficios</returns>
        public IQueryable<dynamic> GetClientes(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                List<ADM_CLIENTES> lista = new List<ADM_CLIENTES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.ADM_CLIENTES.AsNoTracking()
                        .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.ADM_CLIENTES.AsNoTracking()
                        .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                        .Count();

                }
                else
                {
                    lista = _SQLDBEntities.ADM_CLIENTES.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.ADM_CLIENTES.AsNoTracking()
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,                    
                    x.NOMBRE,
                    x.TELEFONO,                    
                    x.DIRECCION,
                    x.CORREO,
                    x.FECHA_NACIMIENTO
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de Clientes: " + e);
                throw new Exception("Error al obtener lista de Clientes");
            }

        }

        public List<long> QREstado_Cuenta(DateTime FechaFin, int cliente)
        {
            try
            {
                var ExamenesEstadoCuenta = _SQLDBEntities.FN_ESTADO_CUENTA(FechaFin, cliente).ToList();

                var ListaQR = ExamenesEstadoCuenta.                                
                                Select(a => a.ID_EXAMEN ).ToList();                      
                return ListaQR;

             }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de ids para Estado de Cuenta: " + e);
                throw new Exception("Error al obtener lista de ids para estado de cuenta");
            }

        }

    }
}
