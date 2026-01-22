    namespace Model
    {
        using System;
        using System.Data.Entity;
        using System.Data.Entity.Infrastructure;
        using System.Data.Entity.Core.Objects;
        using System.Linq;

    public partial class SQLDBEntities : DbContext
    {

        public SQLDBEntities()
        : base("name=LABORATORIOEntities")
        {
            Database.CommandTimeout = 3600 * 10; //10 Horas
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<ADM_ASEGURADORAS> ADM_ASEGURADORAS { get; set; }
        public virtual DbSet<ADM_CAMPANIAS> ADM_CAMPANIAS { get; set; }
        public virtual DbSet<ADM_CARGO_COLABORADOR> ADM_CARGO_COLABORADOR { get; set; }
        public virtual DbSet<ADM_CAT_DEPARTAMENTOS> ADM_CAT_DEPARTAMENTOS { get; set; }
        public virtual DbSet<ADM_CAT_MUNICIPIOS> ADM_CAT_MUNICIPIOS { get; set; }
        public virtual DbSet<ADM_CAT_PAISES> ADM_CAT_PAISES { get; set; }
        public virtual DbSet<ADM_CATEGORIA_EGRESO> ADM_CATEGORIA_EGRESO { get; set; }
        public virtual DbSet<ADM_CLIENTES> ADM_CLIENTES { get; set; }
        public virtual DbSet<ADM_COLABORADORES> ADM_COLABORADORES { get; set; }
        public virtual DbSet<ADM_EGRESOS> ADM_EGRESOS { get; set; }
        public virtual DbSet<ADM_HOSPITALES> ADM_HOSPITALES { get; set; }
        public virtual DbSet<ADM_LABORATORIOS> ADM_LABORATORIOS { get; set; }
        public virtual DbSet<ADM_METODO_PAGO> ADM_METODO_PAGO { get; set; }
        public virtual DbSet<ADM_OTROS_INGRESOS> ADM_OTROS_INGRESOS { get; set; }
        public virtual DbSet<ADM_SUCURSALES> ADM_SUCURSALES { get; set; }
        public virtual DbSet<PAT_EXAMEN_ESTADOS> PAT_EXAMEN_ESTADOS { get; set; }
        public virtual DbSet<PAT_EXAMENES> PAT_EXAMENES { get; set; }
        public virtual DbSet<PAT_SOLICITUD> PAT_SOLICITUD { get; set; }

        public virtual DbSet<PAT_EXAMEN_CAMBIO_PRECIO> PAT_EXAMEN_CAMBIO_PRECIO { get; set; }

        public virtual DbSet<PAT_EXAMENES_IMAGENES> PAT_EXAMENES_IMAGENES { get; set; }
        public virtual DbSet<PAT_EXAMENES_PLANTILLAS> PAT_EXAMENES_PLANTILLAS { get; set; }
        public virtual DbSet<PAT_NOTIFICACIONES> PAT_NOTIFICACIONES { get; set; }
        public virtual DbSet<PAT_PACIENTES> PAT_PACIENTES { get; set; }
        public virtual DbSet<PAT_TIPO_EXAMEN> PAT_TIPO_EXAMEN { get; set; }
        public virtual DbSet<PAT_TIPO_EXAMEN_PRECIOS> PAT_TIPO_EXAMEN_PRECIOS { get; set; }
        public virtual DbSet<PAT_TIPO_MUESTRA> PAT_TIPO_MUESTRA { get; set; }
        public virtual DbSet<SEG_ACCESO_USUARIO> SEG_ACCESO_USUARIO { get; set; }
        public virtual DbSet<SEG_LOG_AUDITORIA> SEG_LOG_AUDITORIA { get; set; }
        public virtual DbSet<SEG_MODULO> SEG_MODULO { get; set; }
        public virtual DbSet<SEG_OPCION> SEG_OPCION { get; set; }
        public virtual DbSet<SEG_PARAMETRO> SEG_PARAMETRO { get; set; }
        public virtual DbSet<SEG_PERMISO> SEG_PERMISO { get; set; }
        public virtual DbSet<SEG_ROL> SEG_ROL { get; set; }
        public virtual DbSet<SEG_ROL_PERMISO> SEG_ROL_PERMISO { get; set; }
        public virtual DbSet<SEG_ROL_USUARIO> SEG_ROL_USUARIO { get; set; }
        public virtual DbSet<SEG_USUARIOS_CLIENTES> SEG_USUARIOS_CLIENTES { get; set; }
        public virtual DbSet<SEG_USUARIOS_HOSPITALES> SEG_USUARIOS_HOSPITALES { get; set; }
        public virtual DbSet<VIEW_CAMPANIAS> VIEW_CAMPANIAS { get; set; }
        public virtual DbSet<VIEW_EXAMENES> VIEW_EXAMENES { get; set; }
        public virtual DbSet<VIEW_IMAGEN_DIAGNOSTICO_EXAMEN> VIEW_IMAGEN_DIAGNOSTICO_EXAMEN { get; set; }
        public virtual DbSet<VIEW_IMAGEN_MACROSCOPICO_EXAMEN> VIEW_IMAGEN_MACROSCOPICO_EXAMEN { get; set; }
        public virtual DbSet<VIEW_IMAGEN_MICROSCOPICO_EXAMEN> VIEW_IMAGEN_MICROSCOPICO_EXAMEN { get; set; }
        public virtual DbSet<VIEW_RESULTADO_EXAMEN> VIEW_RESULTADO_EXAMEN { get; set; }
        public virtual DbSet<VIEW_TIPO_EXAMEN> VIEW_TIPO_EXAMEN { get; set; }
        public virtual DbSet<VIEW_DASH_EXAMEN_X_TIPO> VIEW_DASH_EXAMEN_X_TIPO { get; set; }
        public virtual DbSet<VIEW_COMPARATIVO_MES_ANIO> VIEW_COMPARATIVO_MES_ANIO { get; set; }
        public virtual DbSet<VIEW_PARETO_PAGOS_PENDIENTES> VIEW_PARETO_PAGOS_PENDIENTES { get; set; }

        public virtual DbSet<VIEW_MONITOR> VIEW_MONITOR { get; set; }
        
        public virtual DbSet<VIEW_DASH_ACTUAL_ANTERIOR> VIEW_DASH_ACTUAL_ANTERIOR {get; set;}

        [DbFunction("Entities", "FN_BALANCE_INGRESOS")]
        public virtual IQueryable<FN_BALANCE_INGRESOS_Result> FN_BALANCE_INGRESOS(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_BALANCE_INGRESOS_Result>("[Entities].[FN_BALANCE_INGRESOS](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }

        [DbFunction("Entities", "FN_EGRESOS_RANGO")]
        public virtual IQueryable<FN_EGRESOS_RANGO_Result> FN_EGRESOS_RANGO(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_EGRESOS_RANGO_Result>("[Entities].[FN_EGRESOS_RANGO](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }

        [DbFunction("Entities", "FN_ESTADO_CUENTA")]
        public virtual IQueryable<FN_ESTADO_CUENTA_Result> FN_ESTADO_CUENTA(Nullable<System.DateTime> fECHA_FIN, Nullable<int> cLIENTE)
        {
            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            var cLIENTEParameter = cLIENTE.HasValue ?
                new ObjectParameter("CLIENTE", cLIENTE) :
                new ObjectParameter("CLIENTE", typeof(int));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_ESTADO_CUENTA_Result>("[Entities].[FN_ESTADO_CUENTA](@FECHA_FIN, @CLIENTE)", fECHA_FINParameter, cLIENTEParameter);
        }

        [DbFunction("Entities", "FN_INGRESOS_EN_RANGO")]
        public virtual IQueryable<FN_INGRESOS_EN_RANGO_Result> FN_INGRESOS_EN_RANGO(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_INGRESOS_EN_RANGO_Result>("[Entities].[FN_INGRESOS_EN_RANGO](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }

        [DbFunction("Entities", "FN_INGRESOS_FUERA_RANGO")]
        public virtual IQueryable<FN_INGRESOS_FUERA_RANGO_Result> FN_INGRESOS_FUERA_RANGO(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_INGRESOS_FUERA_RANGO_Result>("[Entities].[FN_INGRESOS_FUERA_RANGO](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }

        [DbFunction("Entities", "FN_OTROS_INGRESOS_RANGO")]
        public virtual IQueryable<FN_OTROS_INGRESOS_RANGO_Result> FN_OTROS_INGRESOS_RANGO(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_OTROS_INGRESOS_RANGO_Result>("[Entities].[FN_OTROS_INGRESOS_RANGO](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }

        [DbFunction("Entities", "FN_PENDIENTES_EN_RANGO")]
        public virtual IQueryable<FN_PENDIENTES_EN_RANGO_Result> FN_PENDIENTES_EN_RANGO(Nullable<System.DateTime> fECHA_INI, Nullable<System.DateTime> fECHA_FIN)
        {
            var fECHA_INIParameter = fECHA_INI.HasValue ?
                new ObjectParameter("FECHA_INI", fECHA_INI) :
                new ObjectParameter("FECHA_INI", typeof(System.DateTime));

            var fECHA_FINParameter = fECHA_FIN.HasValue ?
                new ObjectParameter("FECHA_FIN", fECHA_FIN) :
                new ObjectParameter("FECHA_FIN", typeof(System.DateTime));

            return ((IObjectContextAdapter)this).ObjectContext.CreateQuery<FN_PENDIENTES_EN_RANGO_Result>("[Entities].[FN_PENDIENTES_EN_RANGO](@FECHA_INI, @FECHA_FIN)", fECHA_INIParameter, fECHA_FINParameter);
        }
    }
}