using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Blo.Seguridad;
using System.Text;
using System.Web.Security;
using System.Configuration;
using System.Reflection;
using Ninject;
using Model;

namespace Web.Controllers.Seguridad
{
    [NoCache]
    public class SegLoginController : BaseController
    {
        [Inject]
        public IAccesoUsuarioBlo _accesoUsuarioBlo { get; set; }
        [Inject]
        public IModuloBlo _moduloBlo { get; set; }
        [Inject]
        public IRolUsuarioBlo _rolUsuarioBlo { get; set; }
        [Inject]
        public IRolBlo _rolBlo { get; set; }


        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public ActionResult Index(string USUARIO, string CLAVE)
        {
            if (string.IsNullOrEmpty(USUARIO) || string.IsNullOrEmpty(CLAVE))
            {
                SetErrorText("Debe ingresar usuario y clave");
                return View();
            }

            try
            {
                _rolUsuarioBlo.DatabaseIsValid();
                var rolUsuario = _rolUsuarioBlo.GetRolUsuario(USUARIO);

                if (rolUsuario.ID != 0)
                {
                    if (USUARIO == rolUsuario.USUARIO && GetSHA(CLAVE) == rolUsuario.CLAVE && rolUsuario.ESTADO == "Activo")
                    {

                        try
                        {
                            FormsAuthentication.SignOut();
                        }
                        catch (Exception)
                        {
                        }

                        FormsAuthentication.SetAuthCookie(rolUsuario.USUARIO, false);

                        Session["User"] = rolUsuario;
                        Session["MyNombre"] = rolUsuario.NOMBRE;
                        Session["MyRol"] = rolUsuario.SEG_ROL.NOMBRE;
                        LoadMenu(rolUsuario.ID_ROL);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        SetErrorText("El usuario o contraseña son incorrectos");
                        return View();
                    }
                }
                else
                {
                    SetErrorText("<b>" + USUARIO + "</b>: No tienes acceso a esta aplicación, contacta al administrador.");
                    return View();
                }
            }
            catch (Exception ex)
            {
                ErrorMensaje(ex.Message, this.ToString(), MethodInfo.GetCurrentMethod().Name, ex);
                SetErrorText(ex.Message);

                try
                {
                    FormsAuthentication.SignOut();
                }
                catch (Exception)
                {
                }

                return View();
            }
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult SignOut()
        {
            Session["User"] = null;
            Session["MyNombre"] = null;
            Session["MyRol"] = null;
            Session["OPENBOX"] = null;
            Session["CLOSEBOX"] = null;
            Session["OPENBOXCOLOR"] = null;

            try
            {
                FormsAuthentication.SignOut();
            }
            catch (Exception)
            {
            }
            return RedirectToAction("Index", "SegLogin");
        }

        [Autorizacion]
        private void LoadMenu(int perfil)
        {
            try
            {
                StringBuilder mBuilder = new StringBuilder();
                var opciones = _accesoUsuarioBlo.GetOpcionesxPerfil(perfil);


                if (!opciones.Any())
                    throw new System.ArgumentException("No tiene opciones asignadas a su perfil");

                if (opciones.Any())
                {
                    mBuilder.Append(@"<ul class=""sidebar-menu"">");
                    mBuilder.Append(@"<li class=""header"">MENU PRINCIPAL</li>");

                    //modulos
                    foreach (var m in _moduloBlo.GetAll().Where(m=> opciones.Where(x => x.ID_MODULO == m.ID).Any()).OrderBy(x => x.ID))
                    {
                        mBuilder.Append(@"<li class=""treeview"">");
                        mBuilder.Append(@"<a href=""#"">");
                        mBuilder.Append(@"<i class=""fa fa-th""></i>");
                        mBuilder.Append(@"<span>" + m.DESCRIPCION + @"</span>");
                        mBuilder.Append(@"<i class=""fa fa-angle-left pull-right""></i>");
                        mBuilder.Append(@"</a>");
                        mBuilder.Append(@"<ul class=""treeview-menu"">");

                        //opciones x modulo
                        //1 nivel
                        foreach (var o in opciones.Where(x => x.ID_MODULO == m.ID).OrderBy(x=>x.DESCRIPCION))
                        {
                            if (o.ID_PADRE == -1) // -1 si es una opcion padre
                            {
                                mBuilder.Append(@"<li>");
                                mBuilder.Append(@"<li><a href="""
                                                + o.URL + @"""><i class=""fa fa-circle-o""></i>"
                                                + o.DESCRIPCION
                                                + @"<span class=""pull-right-container"">"
                                                + @" <i class=""fa fa-angle-left pull-right""></i>"
                                                + @"</span>"
                                                + @"</a>");

                                mBuilder.Append(@"<ul class=""treeview-menu"">");

                                //2 nivel
                                foreach (var opcionesHijas in opciones.Where(x => x.ID_PADRE == o.ID).OrderBy(x=>x.DESCRIPCION))
                                {
                                    mBuilder.Append(@"<li>");

                                    //Valida que es una opcion padre
                                    if (opcionesHijas.URL.Trim() == "#")
                                    {
                                        mBuilder.Append(@"<li><a href="""
                                                    + opcionesHijas.URL + @"""><i class=""fa fa-circle-o""></i>"
                                                    + opcionesHijas.DESCRIPCION
                                                    + @"<span class=""pull-right-container"">"
                                                    + @" <i class=""fa fa-angle-left pull-right""></i>"
                                                    + @"</span>"
                                                    + @"</a>");
                                    }
                                    else // no es padre
                                    {
                                        mBuilder.Append(@"<li><a href="""
                                                        + opcionesHijas.URL + @"""><i class=""fa fa-circle-o""></i>"
                                                        + opcionesHijas.DESCRIPCION
                                                        + @"</a></li>");
                                    }

                                    //3 nivel
                                    mBuilder.Append(@"<ul class=""treeview-menu"">");
                                    foreach (var opcionesHijas2 in opciones.Where(x => x.ID_PADRE == opcionesHijas.ID).OrderBy(x=>x.DESCRIPCION))
                                    {
                                        mBuilder.Append(@"<li><a href="""
                                                        + opcionesHijas2.URL + @"""><i class=""fa fa-circle-o""></i>"
                                                        + opcionesHijas2.DESCRIPCION
                                                        + @"</a></li>");
                                    }
                                    mBuilder.Append(@"</ul>");
                                    mBuilder.Append(@"</li>");
                                }

                                mBuilder.Append(@"</ul>");
                                mBuilder.Append(@"</li>");
                            }
                            if (o.ID_PADRE == 0) // es 0 cuando una opcion no es padre ni hijo
                            {
                                mBuilder.Append(@"<li><a href="""
                                                + o.URL + @"""><i class=""fa fa-circle-o""></i>"
                                                + o.DESCRIPCION
                                                + @"</a>");
                            }
                        }

                        mBuilder.Append(@"</ul>");
                        mBuilder.Append(@"</li>");
                    }

                    mBuilder.Append("</ul>");
                    Session["bootstrapMenu"] = mBuilder.ToString();
                }


            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new System.ArgumentException(ex.Message);
            }
        }

    }
}