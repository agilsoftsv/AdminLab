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
   public class DepartamentosBlo : GenericBlo<ADM_CAT_DEPARTAMENTOS>, IDepartamentosBlo
   {
       private IDepartamentosDao _departamentosDao;
       
          public DepartamentosBlo(IDepartamentosDao departamentosDao)
          : base(departamentosDao)
          {
              _departamentosDao =departamentosDao;
          }
   }
}
