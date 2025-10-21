using Biblioteca.Components;
using Biblioteca.Data;
using Biblioteca.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

namespace Biblioteca
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            //<Mud>
            builder.Services.AddMudServices();
            //<Mud>

            //<SeedDb>
            builder.Services.AddTransient<SeedDB>();
            //<SeedDb>


            //<LoginServices>
            builder.Services.AddScoped<LoginServices>();
            //<LoginServices>

            //<Irepository>
             builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            //<Irepository>

            //<dbcontex>
            builder.Services.AddDbContext<DataContext>(x => x.UseSqlServer("name=DBContext"));
            //<dbcontex>


            var app = builder.Build();


            //<SeedData>
            SeedData(app);
            static void SeedData(WebApplication app)
            {
                IServiceScopeFactory? scopedFactory = app.Services.GetService<IServiceScopeFactory>();
                using IServiceScope scope = scopedFactory!.CreateScope();
                SeedDB? service = scope.ServiceProvider.GetService<SeedDB>();
                service!.SeedAsync().Wait();
            }
            //<SeedData>


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }

    //Librerias Necesarias de instalacion
    //Install-Package MudBlazor
    //Install-Package Microsoft.EntityFrameworkCore.SqlServer
    //Install-Package Microsoft.EntityFrameworkCore.Tools
    //Install-Package BCrypt.Net-Next
}
