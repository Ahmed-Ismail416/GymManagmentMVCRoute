using GymManagement.PL.Services.Classes;
using GymManagement.PL.Services.Interfaces;
using GymManagment.BLL;
using GymManagment.BLL.Mapping;
using GymManagment.DAL.Data;
using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interface;
using GymManagment.DAL.UnitOfWork.Classes;
using GymManagment.DAL.UnitOfWork.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.Language.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace studymvc
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            
               

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews()
                            .AddJsonOptions(opt =>
                            {
                                opt.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                            });
            builder.Services.AddDbContext<GymDbContext>(options =>
                                  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //builder.Services.AddScoped<IPlanRepo, PlanRepo>();
            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<ISessionRepo, SessionRepo>();
            builder.Services.AddScoped<ICategoryService,CategoryService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IHomeStatsService, HomeStatsService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                            .AddEntityFrameworkStores<GymDbContext>();

            builder.Services.AddAutoMapper(cfg => {
                cfg.AddMaps(typeof(MappingProfile).Assembly);
            });


            var app = builder.Build();

            await app.MigrateAndSeedDataBaseAsync();


                // Configure the HTTP request pipeline.
                if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseStaticFiles(new StaticFileOptions
            //{      // uploads folder
            //            FileProvider = new PhysicalFileProvider(
            //                             Path.Combine(builder.Environment.ContentRootPath, "Models")),
            //            RequestPath = "/Models"
            //});
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            


            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();
            //app.MapDefaultControllerRoute().WithStaticAssets();

            app.Run();
        }
    }
}
