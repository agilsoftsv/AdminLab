using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Laboratorio
{
   public interface ISolicitudBlo : IGenericBlo<PAT_SOLICITUD>
    {
        IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, string idEstados, long idTipoMuestras,  string searchString = null);

        IQueryable<dynamic> GetMisAsignaciones(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null);
    }
}
