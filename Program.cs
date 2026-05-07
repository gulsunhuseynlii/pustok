using Microsoft.EntityFrameworkCore;
using Pustok.DAL;

namespace Pustok
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDBContext>(opt =>
            {
                opt.UseSqlServer("Server=localhost;Database=PustokTask;Trusted_Connection=true;Encrypt=false");
            }
                );
            var app = builder.Build();
            app.UseStaticFiles();



            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
                );
            app.Run();
        }
    }
}
