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
   public class CargoColaboradorBlo : GenericBlo<ADM_CARGO_COLABORADOR>, ICargoColaboradorBlo
   {
       private ICargoColaboradorDao _cargoColaboradorDao;
       
          public CargoColaboradorBlo(ICargoColaboradorDao cargoColaboradorDao)
          : base(cargoColaboradorDao)
          {
              _cargoColaboradorDao =cargoColaboradorDao;
          }
   }
}
