using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
    public interface ITipoExamenBlo : IGenericBlo<PAT_TIPO_EXAMEN>
    {
        List<VIEW_MONITOR> GetMonitor();
    }
}
