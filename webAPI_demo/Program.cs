namespace webAPI_demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // 1. 添加跨域服务（必须加！否则小程序连不上）
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("all", policy =>
                {
                    policy.AllowAnyOrigin()    // 允许任何来源
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseCors("all");
            app.UseAuthorization();


            app.MapControllers();
            app.Run("http://localhost:5000");
            
        }
    }
}
