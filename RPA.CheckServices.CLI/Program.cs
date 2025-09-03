using RPA.CheckServices.CLI.Services.CheckServices;
using Spectre.Console.Cli;

namespace RPA.CheckServices.CLI
{
    internal class Program
    {
        static int Main(string[] args)
        {
            var app = new CommandApp();
            app.Configure(config =>
            {
                config.SetApplicationName("servicelister");
                config.AddCommand<CheckServicesCommand>("check")
                      .WithDescription("Lista serviços do Windows filtrando por prefixo");
            });


            return app.Run(args);
        }
    }
}
