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
   public class CategoriaEgresoBlo : GenericBlo<ADM_CATEGORIA_EGRESO>, ICategoriaEgresoBlo
   {
       private ICategoriaEgresoDao _categoriaEgresoDao;
       
          public CategoriaEgresoBlo(ICategoriaEgresoDao categoriaEgresoDao)
          : base(categoriaEgresoDao)
          {
              _categoriaEgresoDao =categoriaEgresoDao;
          }
   }
}
