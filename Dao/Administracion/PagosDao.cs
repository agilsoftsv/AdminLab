using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Dao.Administracion
{
    public class PagosDao : GenericDao<PAT_EXAMENES>, IPagosDao
    {
        public IQueryable<dynamic> GetPagosCliente(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {

                List<PAT_EXAMENES> lista = new List<PAT_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;


                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x =>
                            x.ESTADO_PAGO == 0 &&
                            (x.CODIGO + " " + x.ADM_CLIENTES.NOMBRE + " "
                           ).ToUpper().Contains(searchString.Trim().ToUpper())
                         )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                            .Where(x =>
                            x.ESTADO_PAGO == 0 &&
                            (x.CODIGO + " " + x.ADM_CLIENTES.NOMBRE + " "
                            ).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                        .Where(x =>
                            x.ESTADO_PAGO == 0
                         )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.PAT_EXAMENES.AsNoTracking()
                              .Where(x => x.ESTADO_PAGO == 0)
                              .Count();

                }
                return lista.Select(x => new
                {
                    x.ID,
                    x.CODIGO,
                    x.ID_CLIENTE,
                    CLIENTE = x.ADM_CLIENTES.NOMBRE,
                    PACIENTE = x.PAT_PACIENTES.NOMBRE,
                    x.PRECIO_BASE,
                    x.PRECIO_PAGO,
                    x.PAGO_CLIENTE,
                    x.CREADO_EN,
                    x.ACTUALIZADO_EN

                }).AsQueryable();
            }


            catch (Exception e)
            {
                log.Error("Error al obtener pagos de cliente: " + e);
                throw new Exception("Error al obtener pagos de cliente");
            }
        }

        public IQueryable<dynamic> GetPagosAseguradora(out int total, int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {

                List<VIEW_EXAMENES> lista = new List<VIEW_EXAMENES>();
                int start = (page.Value - 1) * limit.Value;
                sortBy = sortBy == null ? "ID_EXAMEN" : sortBy;
                direction = direction == null ? "asc" : direction;
                total = 0;


                //Buscar
                if (!string.IsNullOrWhiteSpace(searchString))
                {
                  


                    lista = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                       .Where(x =>
                             x.ESTADO_PAGO_ASEGURADORA == "PENDIENTE" && x.ID_ASEGURADORA != 0 && x.PORCENTAJE_ASEGURADORA>0 &&
                            (x.CODIGO +" " + x.ASEGURADORA).ToUpper().Contains(searchString.Trim().ToUpper()) 
                            )
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();

                    total = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                            .Where(x =>
                             x.ESTADO_PAGO_ASEGURADORA == "PENDIENTE" && x.ID_ASEGURADORA != 0 && x.PORCENTAJE_ASEGURADORA > 0 &&
                            (x.CODIGO + " " + x.ASEGURADORA).ToUpper().Contains(searchString.Trim().ToUpper())
                            )
                           .Count();

                }
                else
                {
                    lista = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                        .Where(x => x.ESTADO_PAGO_ASEGURADORA == "PENDIENTE" && x.ID_ASEGURADORA != 0  && x.PORCENTAJE_ASEGURADORA > 0)
                        .OrdenarGrid(sortBy, direction)
                        .Skip(start)
                        .Take(limit.Value)
                        .ToList();


                    total = _SQLDBEntities.VIEW_EXAMENES.AsNoTracking()
                          .Where(x => x.ESTADO_PAGO_ASEGURADORA == "PENDIENTE" && x.ID_ASEGURADORA != 0 && x.PORCENTAJE_ASEGURADORA > 0)
                          .Count();

                }
                return lista.Select(x => new
                {
                    x.ID_EXAMEN,
                    x.CODIGO,
                    x.ID_CLIENTE,
                    x.CLIENTE,
                    x.PACIENTE,
                    x.ASEGURADORA,
                    x.PRECIO_BASE,
                    x.PRECIO_PAGO,
                    x.PAGO_ASEGURADORA,
                    x.PORCENTAJE_ASEGURADORA,
                    x.CREADO_EN,
                    x.ACTUALIZADO_EN

                }).AsQueryable();

            }


            catch (Exception e)
            {
                log.Error("Error al obtener pagos de cliente: " + e);
                throw new Exception("Error al obtener pagos de cliente");
            }
        }

    }


}
