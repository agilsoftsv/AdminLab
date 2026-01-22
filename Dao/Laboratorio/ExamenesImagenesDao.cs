using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Model;
using Model.Laboratorio;

namespace Dao.Laboratorio
{
    public class ExamenesImagenesDao : GenericDao<PAT_EXAMENES_IMAGENES>, IExamenesImagenesDao
    {
        // El método ObtenerIdsImagenesPendientes() ha sido reemplazado y renombrado
        // para devolver el DTO y cumplir con el requisito de la interfaz.

        /// <summary>
        /// Obtiene ID, ID_EXAMEN y TIPO_MUESTRA de los registros pendientes, usando proyección para optimizar.
        /// </summary>
        public List<ImagenPendienteDto> ObtenerImagenesPendientesParaMigrar()
        {
            try
            {
                // Usamos GetQueryable() para construir la consulta en el servidor
                return this.GetQueryable()
                           .Where(i => i.FOTO != null && i.RUTA_FOTO_FS == null)
                           .Select(i => new ImagenPendienteDto // <--- Proyección a DTO
                           {
                               ID = i.ID,
                               ID_EXAMEN = i.ID_EXAMEN,
                               TIPO_MUESTRA = i.TIPO_MUESTA
                           })
                           .ToList(); // Materializa SÓLO los DTOs filtrados
            }
            catch (Exception e)
            {
                this.ErrorMensaje(e.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, e);
                throw new Exception("Error obteniendo listado de DTOs pendientes: " + typeof(PAT_EXAMENES_IMAGENES).Name, e);
            }
        }
    }
}