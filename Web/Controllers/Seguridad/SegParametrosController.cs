using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model;
using Blo.Seguridad;
using Blo;
using Web.Controllers;
using Dao;

namespace View.Controllers.Seguridad
{
    [NoCache]
    [Autorizacion]
    public class SegParametrosController : BaseController
    {
        /// <summary>
        /// Propiedades que representan el objeto principal de acceso a logica del negocio.
        /// </summary>
        private readonly IParametroBlo _parametrosBlo;
        private readonly IModuloBlo _moduloBlo;
        /// <summary>
        /// Constructor que permite la inyeccion de los objetos de acceso a 
        /// logica del nogocio utilizados por el controlador
        /// </summary>
        public SegParametrosController(IParametroBlo parametrosBlo, IModuloBlo moduloBlo)
        {
            _parametrosBlo = parametrosBlo;
            _moduloBlo = moduloBlo;
        }

        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public JsonResult GetParametros(int? page, int? limit, string sortBy, string direction, string searchString = null)
        {
            try
            {
                int total;
                int start = (page.Value - 1) * limit.Value;
                var datos = _parametrosBlo.GetAll().AsQueryable();
                var modulos = _moduloBlo.GetAll();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    datos = datos
                             .Where(x => (
                                    x.CODIGO + " " +
                                    x.DESCRIPCION + " " +
                                    x.VALOR
                                    ).ToUpper().Contains(searchString.Trim().ToUpper())
                              ).AsQueryable();
                }

                total = datos.Count();
                var records = SortHelper.OrdenarGrid(datos, sortBy, direction).Skip(start).Take(limit.Value).
                    Select(x => new { x.ID, x.ID_MODULO, x.CODIGO, MODULO = modulos.Where(m => m.ID == x.ID_MODULO).FirstOrDefault().DESCRIPCION, x.VALOR, x.DESCRIPCION });

                return Json(new { records, total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException("Error obteniendo lista los datos");
            }
        }


        [HttpPost]
        public JsonResult Save(SEG_PARAMETRO data)
        {
            SEG_PARAMETRO parametro = new SEG_PARAMETRO();
            string mensaje = PropertiesBlo.msgExito;
            try
            {
                _parametrosBlo.ValidarPermiso(SEG_PERMISO.EDITAR);

                if (data.ID != 0)
                {
                    parametro = _parametrosBlo.GetById(data.ID);
                    parametro.VALOR = data.VALOR;
                    _parametrosBlo.Save(parametro);
                }
                else
                    throw new System.ArgumentException("El ID debe ser diferente de 0, favor validar parametros");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                mensaje = ex.Message;
            }

            return Json(new { mensaje }, JsonRequestBehavior.AllowGet);
        }


    }
}