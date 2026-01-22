using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Administracion
{
    public interface IAseguradoraDao : IGenericDao<ADM_ASEGURADORAS>
    {
        List<ADM_ASEGURADORAS> GetNombre(string nombre);
    }
}
