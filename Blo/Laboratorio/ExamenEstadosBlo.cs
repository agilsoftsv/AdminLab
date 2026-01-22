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
   public class ExamenEstadosBlo : GenericBlo<PAT_EXAMEN_ESTADOS>, IExamenEstadosBlo
   {
       private IExamenEstadosDao _examenEstadosDao;
       
          public ExamenEstadosBlo(IExamenEstadosDao examenEstadosDao)
          : base(examenEstadosDao)
          {
              _examenEstadosDao =examenEstadosDao;
          }
   }
}
