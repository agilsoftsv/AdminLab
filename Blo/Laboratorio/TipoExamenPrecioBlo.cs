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
   public class TipoExamenPrecioBlo : GenericBlo<PAT_TIPO_EXAMEN_PRECIOS>, ITipoExamenPrecioBlo
   {
       private ITipoExamenPrecioDao _tipoExamenPrecioDao;
       
          public TipoExamenPrecioBlo(ITipoExamenPrecioDao tipoExamenPrecioDao)
          : base(tipoExamenPrecioDao)
          {
              _tipoExamenPrecioDao =tipoExamenPrecioDao;
          }
   }
}
