using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Administracion
{
    public interface IAseguradoraBlo : IGenericBlo<ADM_ASEGURADORAS>
    {
        List<ADM_ASEGURADORAS> GetNombre(string nombre);
    }
}
