using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class PacientesDao : GenericDao<PAT_PACIENTES>, IPacientesDao
    {
        /// <summary>
        /// Metodo que permite obtener una lista de pacientes pendientes.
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
        public IQueryable<dynamic> GetPacientes(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                List<PAT_PACIENTES> lista = new List<PAT_PACIENTES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "desc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.PAT_PACIENTES.AsNoTracking()
                        .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();
                            

                        total = _SQLDBEntities.PAT_PACIENTES.AsNoTracking()
                            .Where(x => x.NOMBRE.ToUpper().Contains(searchString))
                            .Count();
                    
                }
                else
                {
                    lista = _SQLDBEntities.PAT_PACIENTES.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_PACIENTES.AsNoTracking()
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.NOMBRE,
                    x.SEXO,
                    GENERO = x.SEXO == "F" ? "Femenino" : "Masculino",
                    x.EDAD
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de pacientes: " + e);
                throw new Exception("Error al obtener lista de pacientes");
            }

        }
    }
}
