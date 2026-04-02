using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace APIs
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            clsCommon.MainConnectionString = Configuration.GetConnectionString("DefaultConnection");
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {  //CORS
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials());
            });

            //Action Log Settings
            //var actionLogSettingSection = Configuration.GetSection("ActionLogSettings");
            //services.Configure<ActionLogSettings>(actionLogSettingSection);

            var amazonS3Configuration = Configuration.GetSection("AmazonS3Configuration");
            services.Configure<AmazonS3Configuration>(amazonS3Configuration);

            //configure strongly typed settings objects
            var documentUploadPathConfiguration = Configuration.GetSection("DocumentUploadPathConfiguration");
            services.Configure<DocumentUploadPathConfiguration>(documentUploadPathConfiguration);

            //--< set uploadsize large files >----
            services.Configure<FormOptions>(options =>
            {
                options.ValueLengthLimit = int.MaxValue;
                options.ValueCountLimit = int.MaxValue;
                options.MultipartBodyLengthLimit = int.MaxValue;
                options.MultipartHeadersLengthLimit = int.MaxValue;
            });
            //--</ set uploadsize large files >----

            // store claims and get for this method //
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            });
            // store claims and get for this method //

            var key = Encoding.ASCII.GetBytes(Constants.EncryptionKey);

            services.AddAuthentication()
               .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    RequireExpirationTime = false,
                };
            });

            //Logger
            services.AddSingleton<ILoggerManager, LoggerManager>();
            services.AddTransient<Controllers.AddressController, Controllers.AddressController>();
            services.AddTransient<Controllers.DocumentController, Controllers.DocumentController>();
            services.AddTransient<Controllers.ContactController, Controllers.ContactController>();
            services.AddTransient<Controllers.EmailConfigController, Controllers.EmailConfigController>(); 
            services.AddTransient<Controllers.ItemCategoryController, Controllers.ItemCategoryController>();
            services.AddTransient<Controllers.ItemTaxJoinController, Controllers.ItemTaxJoinController>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IAmazonS3Service, AmazonS3Service>();
            services.AddScoped<System.Security.Claims.ClaimsPrincipal, System.Security.Claims.ClaimsPrincipal>();

            // configure strongly typed settings objects
           
            var cultureInfo = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            //services.AddScoped<IDapper, Dapperr>();
            // services.AddSwaggerGen();
            services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"Basic Custom Authorization header using the Bearer scheme. \r\n\r\n 
                      Enter 'Bearer' [space] and then your token in the text input below.
                      \r\n\r\nExample: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                             Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });

            });

            /***************** add prefix Barer *************************/
            services
               .AddAuthorization(options =>
               {
                   options.DefaultPolicy = new AuthorizationPolicyBuilder()
                       .RequireAuthenticatedUser()
                       .AddAuthenticationSchemes(AuthenticationSchemeConstants.Bearer)
                       .Build();
               });
            /***************** add prefix Barer *************************/

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.AddHttpContextAccessor();
            services.AddScoped<Dapperr>();

        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }
            if (string.IsNullOrWhiteSpace(env.WebRootPath))
            {
                env.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }
            app.UseCors("CorsPolicy");

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseDefaultFiles();

            app.UseStaticFiles();
            app.UseSession();
            app.UseMvc();

            //app.UseAuthorization();
            app.UseSwagger();
            AppHttpContext.Services = app.ApplicationServices;
            /****************/
            /****************/
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API");
                c.DefaultModelsExpandDepth(-1);
            });
        }
    }
}
