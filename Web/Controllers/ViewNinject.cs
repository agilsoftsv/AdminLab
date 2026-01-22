using Ninject.Modules;
using Ninject.Web.Common;
using System.Web;
using System.Security.Principal;
using Blo.Seguridad;
using Blo.Administracion;
using Blo.Laboratorio;

namespace Web.Controllers
{
    public class ViewNinject : NinjectModule
    {
        public override void Load()
        {
         
            //Seguridad
            Bind<IAccesoUsuarioBlo>().To<AccesoUsuarioBlo>();
            Bind<IModuloBlo>().To<ModuloBlo>();
            Bind<IOpcionBlo>().To<OpcionBlo>();
            Bind<IParametroBlo>().To<ParametroBlo>();
            Bind<IRolBlo>().To<RolBlo>();
            Bind<IRolUsuarioBlo>().To<RolUsuarioBlo>();
            Bind<IPermisoBlo>().To<PermisoBlo>();
            Bind<IRolPermisoBlo>().To<RolPermisoBlo>();
            Bind<IUsuarioClienteBlo>().To<UsuarioClienteBlo>();
            Bind<IUsuarioHospitalBlo>().To<UsuarioHospitalBlo>();
            Bind<IBitacoraBlo>().To<BitacoraBlo>();
            //Administración
            Bind<ISucursalBlo>().To<SucursalBlo>();
            Bind<IAseguradoraBlo>().To<AseguradoraBlo>();
            Bind<ICargoColaboradorBlo>().To<CargoColaboradorBlo>();
            Bind<ICategoriaEgresoBlo>().To<CategoriaEgresoBlo>();
            Bind<IClientesBlo>().To<ClientesBlo>();
            Bind<IColaboradoresBlo>().To<ColaboradoresBlo>();
            Bind<IDepartamentosBlo>().To<DepartamentosBlo>();
            Bind<IEgresosBlo>().To<EgresosBlo>();
            Bind<IMetodoPagoBlo>().To<MetodoPagoBlo>();
            Bind<IMunicipiosBlo>().To<MunicipiosBlo>();
            Bind<IPaisesBlo>().To<PaisesBlo>();
            Bind<IHospitalesBlo>().To<HospitalesBlo>();
            Bind<IOtrosIngresosBlo>().To<OtrosIngresosBlo>();
            Bind<INotificacionesBlo>().To<NotificacionesBlo>();
            Bind<IPacientesBlo>().To<PacientesBlo>();
            Bind<IPagosBlo>().To<PagosBlo>();
            Bind<ILaboratoriosBlo>().To<LaboratoriosBlo>();
            Bind<ICampaniasBlo>().To<CampaniasBlo>();

            //Laboratorio
            Bind<IExamenesBlo>().To<ExamenesBlo>();
            Bind<IExamenEstadosBlo>().To<ExamenEstadosBlo>();
            Bind<ITipoExamenBlo>().To<TipoExamenBlo>();
            Bind<ITipoExamenPrecioBlo>().To<TipoExamenPrecioBlo>();
            Bind<ITipoMuestraBlo>().To<TipoMuestraBlo>();
            Bind<IExamenesImagenesBlo>().To<ExamenesImagenesBlo>();
            Bind<IExamenesPlantillasBlo>().To<ExamenesPlantillasBlo>();
            Bind<IExamenCambioPrecioBlo>().To<ExamenCambioPrecioBlo>();
            Bind<ISolicitudBlo>().To<SolicitudBlo>();
        }
    }
}