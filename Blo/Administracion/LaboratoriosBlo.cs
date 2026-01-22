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
   public class LaboratoriosBlo : GenericBlo<ADM_LABORATORIOS>, ILaboratoriosBlo
   {
       private ILaboratoriosDao _laboratoriosDao;
       
          public LaboratoriosBlo(ILaboratoriosDao laboratoriosDao)
          : base(laboratoriosDao)
          {
              _laboratoriosDao =laboratoriosDao;
          }
   }
}
