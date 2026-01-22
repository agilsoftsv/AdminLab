using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Seguridad
{
    public class BitacoraDao : GenericDao<SEG_LOG_AUDITORIA>, IBitacoraDao
    {
   /// <summary>
   /// 
   /// </summary>
   /// <param name="total"></param>
   /// <param name="page"></param>
   /// <param name="limit"></param>
   /// <param name="sortBy"></param>
   /// <param name="direction"></param>
   /// <param name="searchString"></param>
   /// <returns></returns>
        public IQueryable<dynamic> GetBitacora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {

            try
            {
                List<SEG_LOG_AUDITORIA> lista = new List<SEG_LOG_AUDITORIA>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;

                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    lista = _SQLDBEntities.SEG_LOG_AUDITORIA.AsNoTracking()
                        .Where(x => (                                  
                                  x.TABLA + " " +
                                  x.CAMPO + " " +
                                  x.ACCION + " " +
                                  x.VALOR_ANTERIOR  + " " +
                                  x.VALOR_ACTUAL  + " " +
                                  x.FECHA_HORA + " " +
                                  x.USUARIO).ToUpper().Contains(searchString.Trim().ToUpper()))
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.SEG_LOG_AUDITORIA.AsNoTracking()
                        .Where(x => (                                 
                                  x.TABLA + " " +
                                  x.CAMPO + " " +
                                  x.ACCION + " " +
                                  x.VALOR_ANTERIOR + " " +
                                  x.VALOR_ACTUAL + " " +
                                  x.FECHA_HORA + " " +
                                  x.USUARIO).ToUpper().Contains(searchString.Trim().ToUpper()))
                        .Count();
                }
                else
                {
                    lista = _SQLDBEntities.SEG_LOG_AUDITORIA.AsNoTracking()
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.SEG_LOG_AUDITORIA.AsNoTracking()
                        .Count();
                }


                var records = lista.Select(x => new
                {
                    x.TABLA,
                    x.CAMPO,
                    x.ACCION,
                    x.VALOR_ANTERIOR,
                    x.VALOR_ACTUAL,
                    x.FECHA_HORA,
                    x.USUARIO,
                    x.HOST,
                    x.IP
                }).AsQueryable();
               

                return records;

            }
            catch (Exception e)
            {
                log.Error("Error al obtener las Bitacoras: " + e);
                throw new Exception("Error al obtener las Bitacoras");
            }
        }

        /// <summary>
        /// Metodo para obtener el listado de bitacoras filtrados por un rango de fecha y un top que es el limite de registros a obtener
        /// </summary>
        /// <param name="fechaIni"></param>
        /// <param name="fechaFin"></param>
        /// <param name="top"></param>
        /// <returns></returns>
        public List<SEG_LOG_AUDITORIA> GetBitacoraByfecha(DateTime fechaIni, DateTime fechaFin, int top)
        {
            List<SEG_LOG_AUDITORIA> query = new List<SEG_LOG_AUDITORIA>();
            try
            {
                query = _SQLDBEntities.SEG_LOG_AUDITORIA.AsNoTracking()
                    .Where(x => x.FECHA_HORA >= fechaIni && x.FECHA_HORA <= fechaFin).Take(top)                    
                    .ToList();
            }
            catch (Exception)
            {

                throw;
            }
            return query;
        }
    }
    }

