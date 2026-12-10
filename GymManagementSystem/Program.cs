using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Extensions;
using GymManagementSystem.Profiles;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories_Contract;
using GymManagementSystem.Services;
using GymManagementSystem.Services_Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           // //Another way to add ValidateAntiForgeryToken
           // builder
           //.Services
           //.AddControllersWithViews(options =>{options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());});
            builder.Services.AddControllersWithViews();
            //Dependency Injection. Whenever IPlanRepository is requested, an instance of PlanRepository will be provided.
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
           
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            //Lifetime of AddAutoMapper: Transient
            builder.Services.AddAutoMapper(m=>m.AddProfile(new MappingProfile()));
            //Another way to add AutoMapper:
                 //builder.Services.AddAutoMapper(m=>m.AddProfiles([new MappingProfile(),,]));
                 //builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);



            var app = builder.Build();

           await app.MigrateAndSeddingAsync(); // Migrate And SeddingAsync








            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
