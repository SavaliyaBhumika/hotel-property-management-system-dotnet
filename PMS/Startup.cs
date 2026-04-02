using DBconnection.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;


namespace PMS
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });


            services.Configure<AppSettingsModel>(Configuration.GetSection("ApplicationSettings"));

            var cultureInfo = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            services.AddTransient<Controllers.AddressController, Controllers.AddressController>();
            services.AddTransient<Controllers.DocumentController, Controllers.DocumentController>();
            services.AddTransient<Controllers.ContactController, Controllers.ContactController>();
            services.AddSingleton<Controllers.ProjectTermController, Controllers.ProjectTermController>();
            services.AddSingleton<Controllers.DepartmentController, Controllers.DepartmentController>();
            services.AddSingleton<Controllers.RoleController, Controllers.RoleController>();
            services.AddSingleton<Controllers.UserController, Controllers.UserController>();
            services.AddSingleton<Controllers.FloorController, Controllers.FloorController>();
            services.AddSingleton<Controllers.UserRoleController, Controllers.UserRoleController>();
            services.AddSingleton<Controllers.PropertyController, Controllers.PropertyController>();
            services.AddSingleton<Areas.backoffice.Controllers.AccountController, Areas.backoffice.Controllers.AccountController>();
            services.AddSingleton<Controllers.RightsController, Controllers.RightsController>();
            services.AddSingleton<Controllers.CategoryLocationController, Controllers.CategoryLocationController>();
            services.AddSingleton<Controllers.CategoryController, Controllers.CategoryController>();
            services.AddSingleton<Controllers.ItemCategoryController, Controllers.ItemCategoryController>();
            services.AddSingleton<Controllers.ItemTaxJoinController, Controllers.ItemTaxJoinController>();
            services.AddSingleton<Controllers.DiscountSetUpController, Controllers.DiscountSetUpController>();
            services.AddSingleton<Controllers.RoomTypeController, Controllers.RoomTypeController>();
            services.AddSingleton<Controllers.RateCardController, Controllers.RateCardController>();
            services.AddSingleton<Controllers.RoomController, Controllers.RoomController>();



            services.AddMvc().AddRazorOptions(options => options.AllowRecompilingViewsOnFileChange = true);

            services.AddMvc().AddSessionStateTempDataProvider();
            services.AddDistributedMemoryCache();
            services.AddSession();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // for cookie
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options =>
                    {
                        options.LoginPath = "/Login/Login/";
                        options.ExpireTimeSpan = TimeSpan.FromDays(30);

                    });

            // for cookie
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

            services.AddSignalR();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            // for cookie
            app.UseAuthentication();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();
            app.UseSignalR(routes =>
            {
                routes.MapHub<SignalRPing>("/signalRPing");
            });
            app.UseMvc();
            app.UseCookiePolicy();
            DBconnection.Services.CommonService.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>(), app.ApplicationServices.GetRequiredService<IOptions<AppSettingsModel>>());

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Login}/{action=Login}/{id?}");
                routes.MapRoute(
                  name: "areas",
                  template: "{area}/{controller=Home}/{action=Index}/{id?}"
                );
                routes.MapRoute(
                  name: "Error404",
                  template: "{*url}",
                   defaults: new
                   {
                       controller = "Error",
                       action = "ErrorPage404"
                   });
            });
            

        }
    }
}
