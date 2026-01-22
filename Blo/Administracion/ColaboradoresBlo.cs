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
   public class ColaboradoresBlo : GenericBlo<ADM_COLABORADORES>, IColaboradoresBlo
   {
       private IColaboradoresDao _colaboradoresDao;
       
          public ColaboradoresBlo(IColaboradoresDao colaboradoresDao)
          : base(colaboradoresDao)
          {
              _colaboradoresDao =colaboradoresDao;
          }
   }
}
