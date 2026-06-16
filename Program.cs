
//using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;

namespace DeploymentTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<Models.ApplicationContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("cs")));
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

          var app = builder.Build();
          app.UseSwagger();
          app.UseSwaggerUI(); 
          app.UseAuthorization();
          app.MapControllers();
          app.Run();
            
        }
    }
}
