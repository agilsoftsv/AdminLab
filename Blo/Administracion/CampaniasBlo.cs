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
   public class CampaniasBlo : GenericBlo<ADM_CAMPANIAS>, ICampaniasBlo
   {
       private ICampaniasDao _campaniasDao;
       
          public CampaniasBlo(ICampaniasDao campaniasDao)
          : base(campaniasDao)
          {
              _campaniasDao =campaniasDao;
          }
   }
}
