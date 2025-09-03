using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPA.CheckServices.CLI.Services.CheckServices.Arguments
{
    public class CheckServicesArguments : CommandSettings
    {
        [CommandOption("-p|--prefix")]
        [Description("Prefixo para filtrar os serviços (ex: RPA)")]
        public string Prefix { get; set; }

        [CommandOption("-s|--status")]
        [Description("Filtro do status dos serviços (ex: Stopped | Running)")]
        public string? Status { get; set; }  
    }
}
