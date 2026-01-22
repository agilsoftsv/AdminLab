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
   public class MunicipiosBlo : GenericBlo<ADM_CAT_MUNICIPIOS>, IMunicipiosBlo
   {
       private IMunicipiosDao _municipiosDao;
       
          public MunicipiosBlo(IMunicipiosDao municipiosDao)
          : base(municipiosDao)
          {
              _municipiosDao =municipiosDao;
          }
   }
}
