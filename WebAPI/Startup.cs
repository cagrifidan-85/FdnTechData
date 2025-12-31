using Autofac;
using Business.Abstract;
using Business.Concrete;
using Businnes.Abstract;
using Core.CrossCuttingConserns.Logging;
using Core.Extensions;
using Core.Utilities.Security.Jwt;
using DAL.Abstract;
using DAL.Concrete.EntityFramework;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Text;


namespace FdnTechData.API
{
    public class Startup
    {

        public IConfiguration _configuration { get; }


        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public IContainer ApplicationContainer { get; private set; }
        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            #region CORS Injection
            //https://www.gencayyildiz.com/blog/asp-net-core-uygulamalarinda-corscross-origin-resource-sharing-politikasi-ayarlama/

            //    Genel CORS izni atandý yukarýdaki linkten olasý kýsýtlar için detay alýnabilir
            services.AddCors(options =>
       options.AddDefaultPolicy(builder =>
       builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin())); services.AddCors();
            #endregion         


            #region JWT Injection

            var tokenOptions = _configuration.GetSection("TokenOptions").Get<TokenOptions>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = tokenOptions.Issuer,
                        ValidAudience = tokenOptions.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.SecurityKey))

                    };
                });

            #endregion
            services.AddHttpContextAccessor();

            services.AddControllersWithViews();
            services.AddApiVersioning();

            // Add Swegger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Data.API",
                    Version = "v1",
                    Description = "FidanTech Data Sharing Interface ",

                    Contact = new OpenApiContact { Name = "Contact URL", Url = new System.Uri("https://www.fidantech.com.tr/") },

                    // kullaným kurallarý sayfasýna yönlendirebilirsin
                    TermsOfService = new System.Uri("http://localhost:44317" + "/html/terms.html")
                });

                // Comment Use in Swagger  
                //var xmlFile = $"{ Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlFile = "SwaggerDoc.xml";
                var xmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);

                // JWT Authorize Button Use in Swagger - Defination
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });
                // JWT Authorize Button Use in Swagger - Requirement
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
                // JWT - Authentication
                services.AddAuthentication(option =>
                {
                    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

                }).AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = false,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = _configuration["JwtToken:Issuer"],
                        ValidAudience = _configuration["JwtToken:Issuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtToken:SecretKey"])) //Configuration["JwtToken:SecretKey"]
                    };
                });
            });

            // Custom Exception Handling
            services.AddMvc(options =>
            options.Filters.Add(new ServiceExceptionInterceptor(new LogManager()))

            );

            services.AddControllers().AddNewtonsoftJson(options =>
              options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            );

            //For SQL , if mysql or others use EFContext
            //         services.AddDbContext<EFContext>(options => {
            //    options.UseSqlServer("server=.;database=DataDB;trusted_connection=true;");
            //});
        
            #region Custom_Services Injection ----- .net Core IOC Container(Default)----
            // Tek Instance ile tüm yapýyý oluþturup sistemde heryerden eriþilibilir yapý oluþturuyor SINGLETON
         
            
            //services.AddSingleton<IMachineServices, MachineManager>();
            //services.AddSingleton<IMachineDAL, EFMachineDAL>();

            //services.AddSingleton<IMachineStateServices, MachineStateManager>();
            //services.AddSingleton<IMachineStateDAL, EFMachineStateDAL>();

            //services.AddSingleton<IAlarmServices, AlarmManager>();
            //services.AddSingleton<IAlarmDAL, EFAlarmDAL>();

            //services.AddSingleton<IStateService, StateManager>();
            //services.AddSingleton<IStateDAL, EFStateDAL>();

            //services.AddSingleton<ITransactionServices, PressBrakeWorkManager>();
            //services.AddSingleton<ITransactionPressBrakeDAL, EFPressBrakeTransactionsDAL>();

            //services.AddSingleton<ITransactionServices, LaserWorkManager>();
            //services.AddSingleton<ITransactionLaserDAL, EFLaserTransactionsDAL>();

            //services.AddSingleton<ITransactionServices, PlasmaWorkManager>();
            //services.AddSingleton<ITransactionPlasmaDAL, EFPlasmaTransactionsDAL>();

            //services.AddSingleton<ITransactionServices, PBenderWorkManager>();
            //services.AddSingleton<ITransactionPBenderDAL, EFPBenderTransactionsDAL>();

            //services.AddSingleton<ITransactionServices, PunchWorkManager>();
            //services.AddSingleton<ITransactionPunchDAL, EFPunchTransactionsDAL>();

            //services.AddSingleton<ILogService, LogManager>();


            #endregion

        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHsts();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Data.API v1");

                c.InjectStylesheet("/swagger-ui/custom.css");
                c.InjectJavascript("/swagger-ui/custom.js", "text/javascript");
                c.DocumentTitle = "FdnTech Data Api Connector";
            });

            app.UseDefaultFiles();
            app.UseStaticFiles(); // For the wwwroot folder if you need it

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });



            //// DB Create Inýt when not exist
            //db.Database.EnsureCreated();
        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            // Register your Dependencies with Autofac
            // Custom_Services Injection ----- .net Core Autofac IOC Container 
            builder.RegisterType<MachineManager>().As<IMachineServices>().SingleInstance();
            builder.RegisterType<EFMachineDAL>().As<IMachineDAL>().SingleInstance();

            builder.RegisterType<AlarmManager>().As<IAlarmServices>().SingleInstance();
            builder.RegisterType<EFAlarmDAL>().As<IAlarmDAL>().SingleInstance();

            builder.RegisterType<StateManager>().As<IStateService>().SingleInstance();
            builder.RegisterType<EFStateDAL>().As<IStateDAL>().SingleInstance();

            builder.RegisterType<MachineStateManager>().As<IMachineStateServices>().SingleInstance();
            builder.RegisterType<EFMachineStateDAL>().As<IMachineStateDAL>().SingleInstance();
           
            builder.RegisterType<LaserWorkManager>().As<ILaserServices>().SingleInstance();
            builder.RegisterType<EFLaserTransactionsDAL>().As<ITransactionLaserDAL>().SingleInstance();    

            builder.RegisterType<PressBrakeWorkManager>().As<IPressBrakeServices>().SingleInstance();
            builder.RegisterType<EFPressBrakeTransactionsDAL>().As<ITransactionPressBrakeDAL>().SingleInstance();

            builder.RegisterType<PlasmaWorkManager>().As<IPlasmaServices>().SingleInstance();
            builder.RegisterType<EFPlasmaTransactionsDAL>().As<ITransactionPlasmaDAL>().SingleInstance();

            builder.RegisterType<PBenderWorkManager>().As<IPBenderServices>().SingleInstance();
            builder.RegisterType<EFPBenderTransactionsDAL>().As<ITransactionPBenderDAL>().SingleInstance();

            builder.RegisterType<PunchWorkManager>().As<IPunchServices>().SingleInstance();
            builder.RegisterType<EFPunchTransactionsDAL>().As<ITransactionPunchDAL>().SingleInstance();

            builder.RegisterType<MachineStateManager>().As<IMachineStateServices>().SingleInstance();
            builder.RegisterType<EFMachineStateDAL>().As<IMachineStateDAL>().SingleInstance();

            builder.RegisterType<LogManager>().As<ILogService>().SingleInstance();           

        }





    }
}
