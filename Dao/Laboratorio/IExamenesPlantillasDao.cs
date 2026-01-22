using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public interface IExamenesPlantillasDao : IGenericDao<PAT_EXAMENES_PLANTILLAS>
    {
        List<PAT_EXAMENES_PLANTILLAS> GetPlantilla(string tipo, int examen);
        IQueryable<dynamic> GetExamenesPlantillas(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
    }
}
