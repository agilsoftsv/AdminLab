using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Blo;

namespace Blo.Administracion
{
    public interface IPagosBlo : IGenericBlo<PAT_EXAMENES>
    {
        IQueryable<dynamic> GetPagosCliente(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);

        IQueryable<dynamic> GetPagosAseguradora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
    }
}
