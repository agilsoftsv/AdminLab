using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
    public interface IExamenesPlantillasBlo : IGenericBlo<PAT_EXAMENES_PLANTILLAS>
    {
        List<PAT_EXAMENES_PLANTILLAS> GetPlantilla(string tipo,int examen);
        IQueryable<dynamic> GetExamenesPlantillas(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
        
    }
}
