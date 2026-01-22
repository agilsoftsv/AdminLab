using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Administracion
{
    public class AseguradoraDao : GenericDao<ADM_ASEGURADORAS>, IAseguradoraDao
    {
        public List<ADM_ASEGURADORAS> GetNombre(string nombre)
        {
            List<ADM_ASEGURADORAS> lista = new List<ADM_ASEGURADORAS>();

            try
            {

                lista = _SQLDBEntities.ADM_ASEGURADORAS.AsNoTracking()
                                  .Where(x => x.NOMBRE.Trim() == nombre.Trim())
                                  .ToList();
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de nombres de Aseguradoras", e);
            }

            return lista;
        }
    }
}
