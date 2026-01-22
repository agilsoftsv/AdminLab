using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public class TipoExamenDao : GenericDao<PAT_TIPO_EXAMEN>, ITipoExamenDao
    {


        public List<VIEW_MONITOR> GetMonitor()
        {
            try
            {
                List<VIEW_MONITOR> lista = new List<VIEW_MONITOR>();

                lista = _SQLDBEntities.VIEW_MONITOR.AsNoTracking().ToList();


                return lista;

            }


            catch (Exception e)
            {
                log.Error("Error al obtener MONITOR: " + e);
                throw new Exception("Error al obtener MONITOR");
            }

        }
    }
}
