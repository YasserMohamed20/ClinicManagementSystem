
using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using Clinic.Core.Services.Contract;
using Clinic.Errors;
using Clinic.Extensions;
using Clinic.Helper;
using Clinic.Hubb;
using Clinic.Middleware;
using Clinic.Repository;
using Clinic.Repository.Data.Identity;
using Clinic.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using System.Threading.Tasks;

namespace Clinic
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            QuestPDF.Settings.License = LicenseType.Community;

            #region CORS Configuration
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllPolicy", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin(); 
                });
            });
            #endregion

            #region Services Configration
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(option => 
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddIdentitService(builder.Configuration);
            builder.Services.AddSignalR();
            builder.Services.AddScoped<IRealTimeNotifier, SignalRNotifier>();
            builder.Services.AddScoped< INotificationService, NotificationService>();
            builder.Services.AddScoped<IInvoicePdfService, InvoicePdfService>();

            #region ValidationError
            builder.Services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = (actionDbcontext) =>
                {
                    var erorre = actionDbcontext.ModelState.Where(e => e.Value.Errors.Count() > 0)
                                                         .SelectMany(e => e.Value.Errors)
                                                         .Select(e => e.ErrorMessage).ToList();
                    var responce = new ApiValidationErrorResponse()
                    {
                        Errors = erorre

                    };
                    return new BadRequestObjectResult(responce);
                };

            });
            #endregion

            #endregion

            #region Swagger Configuration

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Clinic Management API", Version = "v1" });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token.",
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] {}
                    }
                });
            });

            #endregion

            var app = builder.Build();

            #region Update_Database
            using var Scope = app.Services.CreateAsyncScope();
            var Services=Scope.ServiceProvider;
            var DbContext = Services.GetRequiredService<ClinicDbContext>();
            var LggerFactory = Services.GetRequiredService<ILoggerFactory>();
            try
            {
                await DbContext.Database.MigrateAsync();
            
                var roleManager = Services.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roles = { "Admin", "Doctor", "Nurse" };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }

                // ?? »⁄œ „«   √ﬂœ ≈‰ «·‹ Roles „ÊÃÊœ…
                var uuserManager = Services.GetRequiredService<UserManager<AppUser>>();
                await IdentityDbContextSeed.IdentitySeed(uuserManager);
            }
            catch (Exception ex)
            {
                var logger = LggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "An Error Occurs During Applay to Database");
            }
            #endregion

            #region  Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMiddleware<ExceptionMiddleware>();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStatusCodePagesWithReExecute("/errors/{0}");
            app.UseStaticFiles();
            app.UseCors("AllowAllPolicy");
            app.UseHttpsRedirection();
            app.MapControllers();
            app.MapHub<NotificationHub>("/notificationHub");
            app.UseAuthentication();
            app.UseAuthorization();

            #endregion

            app.Run();
        }
    }
}
