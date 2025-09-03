using Spectre.Console.Cli;
using Spectre.Console;
using RPA.CheckServices.CLI.Services.CheckServices.Arguments;
using System.ServiceProcess;
using System.Management;
using System.Reflection;
using System.Text.Json;

namespace RPA.CheckServices.CLI.Services.CheckServices
{
    public class CheckServicesCommand : Command<CheckServicesArguments>
    {
        public override int Execute(CommandContext context, CheckServicesArguments settings)
        {

            DrawHeader(settings);
         
            string prefix = settings.Prefix.ToUpper();


            string wmiQuery = $"SELECT Name, DisplayName, State, StartMode, StartName, PathName " +
                  $"FROM Win32_Service WHERE Name LIKE '{prefix}%'";

            if (!string.IsNullOrWhiteSpace(settings.Status))
            {
                // Garante que o status informado é válido
                string status = settings.Status.Trim();
                wmiQuery += $" AND State = '{status}'";
            }



            // Consulta WMI
            var searcher = new ManagementObjectSearcher(wmiQuery);

 

            var services = searcher.Get();

            if (services.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]Nenhum serviço encontrado com prefixo '{prefix}'[/]");
                return 0;
            }



            int lastWidth = Console.WindowWidth;

            DrawTable(services, prefix);

            // Loop para redesenhar a tabela quando o terminal for redimensionado
            while (true)
            {
                if (Console.WindowWidth != lastWidth)
                {
                    lastWidth = Console.WindowWidth;
                    Console.Clear();
                    DrawHeader(settings);
                    DrawTable(services, prefix);


                }

                System.Threading.Thread.Sleep(200); // evita uso excessivo de CPU
            }

            return 0;
        }


        private void DrawHeader(CheckServicesArguments settings)
        {
            // Título grande
            AnsiConsole.Write(
                new FigletText("HealthCheck RPA")
                    .Centered()
                    .Color(Color.Green));

            AnsiConsole.MarkupLine($"[yellow]Filtrando serviços com prefixo:[/] {settings.Prefix.ToUpper()}\n");
        }

        private void DrawTable(ManagementObjectCollection services, string prefix)
        {


            // Cria tabela
            var table = new Table();
            table.Border = TableBorder.Rounded;
            table.AddColumn("Nome do Serviço");
            table.AddColumn("Display Name");
            table.AddColumn("Status");
            table.AddColumn("Tipo Inicialização");
            table.AddColumn("Fazer Logon como");
            table.AddColumn("Caminho Binários");
            table.Expand();

            foreach (ManagementObject svc in services)
            {
                string status = svc["State"].ToString();
                string color = status == "Running" ? "green" :
                               status == "Stopped" ? "red" : "yellow";

                string startMode = svc["StartMode"].ToString();
                string startName = svc["StartName"].ToString();

                var path = svc["PathName"]?.ToString().Trim('"') ?? "Não disponível";


                table.AddRow(
                    svc["Name"].ToString(),
                    svc["DisplayName"].ToString(),
                    $"[{color}]{status}[/]",
                    startMode,
                    startName,
                    path
                );

            }

            AnsiConsole.Write(table);
        }
    }
}
