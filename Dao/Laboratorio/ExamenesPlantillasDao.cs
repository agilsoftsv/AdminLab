using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class ExamenesPlantillasDao : GenericDao<PAT_EXAMENES_PLANTILLAS>,IExamenesPlantillasDao
    {
        public List<PAT_EXAMENES_PLANTILLAS> GetPlantilla(string tipo,int examen)
        {
            List<PAT_EXAMENES_PLANTILLAS> lista = new List<PAT_EXAMENES_PLANTILLAS>();

            try
            {

                lista = _SQLDBEntities.PAT_EXAMENES_PLANTILLAS
                                  .Where(x => x.TIPO_PLANTILLA == tipo && x.ID_EXAMEN==examen)
                                  .ToList();
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de plantillas", e);
            }

            return lista;
        }

        public IQueryable<dynamic> GetExamenesPlantillas(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                List<PAT_EXAMENES_PLANTILLAS> lista = new List<PAT_EXAMENES_PLANTILLAS>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    searchString = searchString.Trim().ToUpper();

                    lista = _SQLDBEntities.PAT_EXAMENES_PLANTILLAS.AsNoTracking()
                        .Where(x => x.NOMBRE_PLANTILLA.ToUpper().Contains(searchString))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES_PLANTILLAS.AsNoTracking()
                        .Where(x => x.NOMBRE_PLANTILLA.ToUpper().Contains(searchString))
                        .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES_PLANTILLAS.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES_PLANTILLAS.AsNoTracking()
                        .Count();
                }

                var records = lista.Select(x => new
                {
                    x.ID,
                    x.ID_EXAMEN,                    
                    x.NOMBRE_PLANTILLA,
                    x.TIPO_PLANTILLA,
                    TIPO= _SQLDBEntities.PAT_TIPO_EXAMEN.Where(z => z.ID == x.ID_EXAMEN).Select(z => z.NOMBRE),                                                          
                }).AsQueryable();

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener lista de plantillas: " + e);
                throw new Exception("Error al obtener lista de plantillas");
            }
        }
    }
}
