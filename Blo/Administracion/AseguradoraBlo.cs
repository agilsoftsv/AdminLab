using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Administracion;

namespace Blo.Administracion
{
    public class AseguradoraBlo : GenericBlo<ADM_ASEGURADORAS>, IAseguradoraBlo
    {
        private IAseguradoraDao _aseguradoraDao;

        public AseguradoraBlo(IAseguradoraDao aseguradoraDao)
        : base(aseguradoraDao)
        {
            _aseguradoraDao = aseguradoraDao;
        }

        public List<ADM_ASEGURADORAS> GetNombre(string nombre)
        {
            List<ADM_ASEGURADORAS> lista = new List<ADM_ASEGURADORAS>();

            try
            {

                lista = _aseguradoraDao.GetNombre(nombre);
                                  
            }
            catch (Exception e)
            {
                log.Error("Error cargando listado de nombres de Aseguradoras", e);
            }

            return lista;
        }
    }
}
