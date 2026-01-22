using System.Collections.Generic;
using Model;
using Model.Laboratorio; 

namespace Dao.Laboratorio
{
    public interface IExamenesImagenesDao : IGenericDao<PAT_EXAMENES_IMAGENES>
    {
        /// <summary>
        /// Obtiene ID, ID_EXAMEN y TIPO_MUESTRA de los registros pendientes, usando proyección para optimizar.
        /// </summary>
        List<ImagenPendienteDto> ObtenerImagenesPendientesParaMigrar();

        // Si aquí existía 'List<long> ObtenerIdsImagenesPendientes();', ¡DEBE SER ELIMINADO!
    }
}