using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SisFuncionarios.Data;
using SisFuncionarios.Repository;
using SisFuncionarios.Views;
using SisFuncionarios.Service;
using System.Configuration;

namespace SisFuncionarios {
    static class Program {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main() {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            var form1 = ServiceProvider.GetRequiredService<MainForm>();
            Application.Run(form1);
        }

        private static void ConfigureServices(IServiceCollection services) {

            var connectionString = ConfigurationManager
                .ConnectionStrings["SisFuncionariosDB"]
                .ConnectionString;

            services.AddDbContext<ProfissionalContext>(options =>
                options.UseSqlServer(connectionString)
            );

            services.AddScoped<IProfissionalRepository, ProfissionalRepository>();

            services.AddScoped<IProfissionalService, ProfissionalService>();

            services.AddTransient<MainForm>();
            services.AddTransient<FormCrudProfissional>();
        }
    }
}
