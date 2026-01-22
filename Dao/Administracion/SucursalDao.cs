using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Administracion
{
    public class SucursalDao:GenericDao<ADM_SUCURSALES>,ISucursalDao
    {
        public List<ADM_SUCURSALES> GetCod(string codigo)
        {
            List<ADM_SUCURSALES> lista = new List<ADM_SUCURSALES>();

            try
            {

                lista = _SQLDBEntities.ADM_SUCURSALES
                                  .Where(x => x.CODIGO == codigo)
                                  .ToList();
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de codigos de Sucursal", e);
            }

            return lista;
        }
       
        /// <summary>
        /// Metodo que permite obtener una lista de Sucursales.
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
        public IQueryable<dynamic> GetSucursales(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                List<ADM_SUCURSALES> lista = new List<ADM_SUCURSALES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.ADM_SUCURSALES.AsNoTracking()
                        .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.ADM_SUCURSALES.AsNoTracking()
                        .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                        .Count();

                }
                else
                {
                    lista = _SQLDBEntities.ADM_SUCURSALES.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.ADM_SUCURSALES.AsNoTracking()
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.NOMBRE,
                    x.ID_PAIS,
                    PAIS = _SQLDBEntities.ADM_CAT_PAISES.Where(z => z.ID == x.ID_PAIS).Select(z => z.DESCRIPCION),
                    x.ID_DEPARTAMENTO,
                    DEPARTAMENTO = _SQLDBEntities.ADM_CAT_DEPARTAMENTOS.Where(w => w.ID == x.ID_DEPARTAMENTO && w.ID_PAIS == x.ID_PAIS).Select(w => w.DESCRIPCION),                    
                    x.ID_MUNICIPIO,
                    MUNICIPIO = _SQLDBEntities.ADM_CAT_MUNICIPIOS.Where(v => v.ID == x.ID_MUNICIPIO && v.ID_DEPARTAMENTO == x.ID_DEPARTAMENTO).Select(v => v.DESCRIPCION),
                    x.TELEFONO,
                    x.CORREO,
                    x.DIRECCION
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de sucursales: " + e);
                throw new Exception("Error al obtener lista de sucursales");
            }

        }
        
    }
}
