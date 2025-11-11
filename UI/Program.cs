using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PlugInBase;
using System.Diagnostics;
using System.Reflection;

namespace DigitalScale
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using var host = CreateBuilder().Build();
            var mainForm = host.Services.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }

        static IHostBuilder CreateBuilder()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    var commands = GetCommands();
                    commands = commands.OrderBy(x => x.Name).ToList();
                    services.AddSingleton(commands);
                    services.AddTransient<MainForm>();
                });
        }

        static IEnumerable<IDigitalScaleCommand> GetCommands()
        {
            var ret = new List<IDigitalScaleCommand>();
            var binDir = Environment.CurrentDirectory;
            var plugInDir = Path.Combine(binDir, "PlugIn");
            var files = Directory.GetFiles(plugInDir, "*.dll").ToList();
            var commands = files.SelectMany(pluginPath =>
            {
                var pluginAssembly = LoadPlugin(pluginPath);
                return CreateCommands(pluginAssembly);
            }).ToList();
            foreach (var command in commands)
            {
                if (command == null)
                    continue;
                Debug.WriteLine($"-- {command?.Name} --");
                ret.Add(command!);
            }
            return ret;
        }

        static Assembly LoadPlugin(string assemblyPath)
        {
            Debug.WriteLine($"Loading commands from: {assemblyPath}");
            var loadContext = new PluginLoadContext(assemblyPath);
            return loadContext.LoadFromAssemblyPath(assemblyPath);
        }

        static IEnumerable<IDigitalScaleCommand> CreateCommands(Assembly assembly)
        {
            foreach (var type in assembly.GetTypes())
            {
                if (type is not null &&
                    type.GetInterfaces().Any(intf => intf.FullName?.Contains(nameof(IDigitalScaleCommand)) ?? false))
                {
                    var result = Activator.CreateInstance(type) as IDigitalScaleCommand;
                    if (result != null)
                    {
                        yield return result;
                    }
                }
            }
        }
    }
}