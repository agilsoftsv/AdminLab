using Dao.Administracion;
using Dao.Laboratorio;
using Dao.Seguridad;
using Ninject.Modules;

namespace Blo
{
    public class NinjectBlo : NinjectModule
    {
        public override void Load()
        {
            //Seguridad
            Bind<IAccesoUsuarioDao>().To<AccesoUsuarioDao>();
            Bind<IModuloDao>().To<ModuloDao>();
            Bind<IOpcionDao>().To<OpcionDao>();
            Bind<IParametroDao>().To<ParametroDao>();
            Bind<IRolDao>().To<RolDao>();
            Bind<IRolUsuarioDao>().To<RolUsuarioDao>();
            Bind<IPermisoDao>().To<PermisoDao>();
            Bind<IRolPermisoDao>().To<RolPermisoDao>();
            Bind<IUsuarioClienteDao>().To<UsuarioClienteDao>();
            Bind<IUsuarioHospitalDao>().To<UsuarioHospitalDao>();
            Bind<IBitacoraDao>().To<BitacoraDao>();

            //Administración
            Bind<ISucursalDao>().To<SucursalDao>();
            Bind<IAseguradoraDao>().To<AseguradoraDao>();
            Bind<ICargoColaboradorDao>().To<CargoColaboradorDao>();
            Bind<ICategoriaEgresoDao>().To<CategoriaEgresoDao>();
            Bind<IClientesDao>().To<ClientesDao>();
            Bind<IColaboradoresDao>().To<ColaboradoresDao>();
            Bind<IDepartamentosDao>().To<DepartamentosDao>();
            Bind<IEgresosDao>().To<EgresosDao>();
            Bind<IMetodoPagoDao>().To<MetodoPagoDao>();
            Bind<IMunicipiosDao>().To<MunicipiosDao>();
            Bind<IPaisesDao>().To<PaisesDao>();
            Bind<IHospitalesDao>().To<HospitalesDao>();
            Bind<IOtrosIngresosDao>().To<OtrosIngresosDao>();
            Bind<INotificacionesDao>().To<NotificacionesDao>();
            Bind<IPacientesDao>().To<PacientesDao>();
            Bind<IPagosDao>().To<PagosDao>();
            Bind<ILaboratoriosDao>().To<LaboratoriosDao>();
            Bind<ICampaniasDao>().To<CampaniasDao>();

            //Laboratorio
            Bind<IExamenesDao>().To<ExamenesDao>();
            Bind<IExamenEstadosDao>().To<ExamenEstadosDao>();
            Bind<ITipoExamenDao>().To<TipoExamenDao>();
            Bind<ITipoExamenPrecioDao>().To<TipoExamenPrecioDao>();
            Bind<ITipoMuestraDao>().To<TipoMuestraDao>();
            Bind<IExamenesImagenesDao>().To<ExamenesImagenesDao>();
            Bind<IExamenesPlantillasDao>().To<ExamenesPlantillasDao>();
            Bind<IExamenCambioPrecioDao>().To<ExamenCambioPrecioDao>();
            Bind<ISolicitudDao>().To<SolicitudDao>();
        }
    }
}