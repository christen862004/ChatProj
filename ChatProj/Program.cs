using ChatProj.Hubs;

namespace ChatProj
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSignalR();//register signar requierd service (register All hubs)
            builder.Services.AddCors(options => {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyMethod().AllowAnyHeader().AllowCredentials()
                    .SetIsOriginAllowed(url => true);
                
                });
            
            });
            
            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();
            
            app.UseCors();

            app.UseRouting();

            app.UseAuthorization();

            //Chat 
            app.MapHub<ChatHub>("ChatBot");
            app.MapHub<ProductHub>("ProuctHub");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

