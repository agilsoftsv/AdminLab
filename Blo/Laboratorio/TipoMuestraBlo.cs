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
   public class TipoMuestraBlo : GenericBlo<PAT_TIPO_MUESTRA>, ITipoMuestraBlo
   {
       private ITipoMuestraDao _tipoMuestraDao;
       
          public TipoMuestraBlo(ITipoMuestraDao tipoMuestraDao)
          : base(tipoMuestraDao)
          {
              _tipoMuestraDao =tipoMuestraDao;
          }
   }
}
