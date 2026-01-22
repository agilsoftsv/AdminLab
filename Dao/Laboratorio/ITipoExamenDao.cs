using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public interface ITipoExamenDao : IGenericDao<PAT_TIPO_EXAMEN>
    {
        List<VIEW_MONITOR> GetMonitor();
    }
}
