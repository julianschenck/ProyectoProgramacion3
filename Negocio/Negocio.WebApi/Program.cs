
using AccesoDatos.EntityFramework;
using AccesoDatos.EntityFramework.Repositorios;
using Microsoft.EntityFrameworkCore;
using Negocio.InterfacesRepositorio;
using Negocio.LogicaAplicacion.CasosDeUso.PagoCU;
using Negocio.LogicaAplicacion.InterfacesDeCasosDeUso.Pago;

namespace Negocio.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Configuracion de Base de datos
            builder.Services.AddDbContext<NegocioContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("Negocio")
                )
            );
            //Inicialización de Repositorios
            builder.Services.AddScoped<IPagoRepositorio, RepositorioPagoEF>();

            //Inicialización de casos de uso
            builder.Services.AddScoped<IObtenerPagoPorId, ObtenerPagoPorIdCU>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
