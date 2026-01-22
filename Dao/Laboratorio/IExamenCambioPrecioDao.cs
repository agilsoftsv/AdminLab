using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Laboratorio
{
    public interface IExamenCambioPrecioDao:IGenericDao<PAT_EXAMEN_CAMBIO_PRECIO>
    {
        List<PAT_EXAMEN_CAMBIO_PRECIO> GetCambios(long examen);


        IQueryable<dynamic> GetSolicitudesUsuario(out int total, int? page, int? limit, string sortBy, string direction, SEG_ROL_USUARIO user, string searchString = null);

        IQueryable<dynamic> GetSolicitudes(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null);
    }
}
