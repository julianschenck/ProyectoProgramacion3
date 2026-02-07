using AccesoDatos.EntityFramework;
using AccesoDatos.EntityFramework.Repositorios;
using Microsoft.EntityFrameworkCore;
using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.CasosDeUso.AuditoriaCU;
using Negocio.LogicaAplicacion.CasosDeUso.EquipoCU;
using Negocio.LogicaAplicacion.CasosDeUso.Pago;
using Negocio.LogicaAplicacion.CasosDeUso.PagoCU;
using Negocio.LogicaAplicacion.CasosDeUso.TipoGastoCU;
using Negocio.LogicaAplicacion.CasosDeUso.UsuarioCU;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Auditoria;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Equipo;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.TipoGasto;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Usuario;

namespace NegocioWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddSession();

            //Configuracion de Base de datos
            builder.Services.AddDbContext<NegocioContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("Negocio")
                )
            );

            //Inicialización de Repositorios
            builder.Services.AddScoped<ITipoGastoRepositorio, RepositorioTipoGastoEF>();
            builder.Services.AddScoped<IUsuarioRepositorio, RepositorioUsuarioEF>();
            builder.Services.AddScoped<IPagoRepositorio, RepositorioPagoEF>();
            builder.Services.AddScoped<IEquipoRepositorio, RepositorioEquipoEF>();
            builder.Services.AddScoped<IAuditoriaRepositorio, RepositorioAuditoriaEF>();

            //Inicialización de Casos de Uso
            //TipoGasto
            builder.Services.AddScoped<IAltaTipoGasto, AltaTipoGastoCU>();
            builder.Services.AddScoped<IBorrarTipoGasto, BorrarTipoGastoCU>();
            builder.Services.AddScoped<IEditarTipoGasto, EditarTipoGastoCU>();
            builder.Services.AddScoped<IObtenerTipoGastoPorId, ObtenerTipoGastoPorIdCU>();
            builder.Services.AddScoped<IObtenerTipoGastos, ObtenerTipoGastoCU>();
            //Usuario
            builder.Services.AddScoped<ILogin, LoginCU>();
            builder.Services.AddScoped<IAltaUsuario, AltaUsuarioCU>();
            builder.Services.AddScoped<IObtenerUsuarioPorId, ObtenerUsuarioPorIdCU>();
            builder.Services.AddScoped<IExisteEmail, ExisteEmailCU>();  
            //Pago
            builder.Services.AddScoped<IAltaRecurrente, AltaRecurrenteCU>();
            builder.Services.AddScoped<IAltaUnico, AltaUnicoCU>();
            builder.Services.AddScoped<IObtenerPagos, ObtenerPagosCU>();
            builder.Services.AddScoped<IListadoMensualDePagos, ListadoMensualPagosCU>();
            builder.Services.AddScoped<IObtenerPagosMayorAMonto, ObtenerPagosMayorAMontoCU>();
            builder.Services.AddScoped<IExisteTipoGastoEnPago, ExisteTipoGastoEnPagoCU>();
            builder.Services.AddScoped<IObtenerPagoPorId, ObtenerPagoPorIdCU>();
            //Equipo
            builder.Services.AddScoped<IObtenerEquipos, ObtenerEquiposCU>();
            //Auditoria
            builder.Services.AddScoped<IAltaAuditoria, AltaAuditoriaCU>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
