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
   public class TipoExamenBlo : GenericBlo<PAT_TIPO_EXAMEN>, ITipoExamenBlo
   {
       private ITipoExamenDao _tipoExamenDao;
       
          public TipoExamenBlo(ITipoExamenDao tipoExamenDao)
          : base(tipoExamenDao)
          {
              _tipoExamenDao =tipoExamenDao;
          }

        public List<VIEW_MONITOR> GetMonitor()
        {
            return _tipoExamenDao.GetMonitor().ToList();
        }
   }
}
