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
   public class MetodoPagoBlo : GenericBlo<ADM_METODO_PAGO>, IMetodoPagoBlo
   {
       private IMetodoPagoDao _metodoPagoDao;
       
          public MetodoPagoBlo(IMetodoPagoDao metodoPagoDao)
          : base(metodoPagoDao)
          {
              _metodoPagoDao =metodoPagoDao;
          }
   }
}
