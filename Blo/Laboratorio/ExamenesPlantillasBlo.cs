using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Laboratorio;

namespace Blo.Laboratorio
{
    public class ExamenesPlantillasBlo : GenericBlo<PAT_EXAMENES_PLANTILLAS>, IExamenesPlantillasBlo
    {
        private IExamenesPlantillasDao _examenesPlantillasDao;

        public ExamenesPlantillasBlo(IExamenesPlantillasDao examenesPlantillasDao)
          : base(examenesPlantillasDao)
          {
            _examenesPlantillasDao = examenesPlantillasDao;
        }

        public List<PAT_EXAMENES_PLANTILLAS> GetPlantilla(string tipo,int examen)
        {
            List<PAT_EXAMENES_PLANTILLAS> lista = new List<PAT_EXAMENES_PLANTILLAS>();

            try
            {
                lista = _examenesPlantillasDao.GetPlantilla(tipo, examen);
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de plantillas", e);
            }

            return lista;
        }

        public IQueryable<dynamic> GetExamenesPlantillas(out int total, int? page, int? limit, string sortBy, string direction,  string searchString = null)
        {
            return _examenesPlantillasDao.GetExamenesPlantillas(out total, page, limit, sortBy, direction, searchString);
        }
    }
}
