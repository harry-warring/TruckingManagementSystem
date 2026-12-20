using System;
using Spectre.Console;
using ManageTrucks;
using ManageLoads;

namespace TruckingManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            RunMainMenu();
        }

        static void RunMainMenu()
        {
            Console.Clear();
            bool running = true;
            while (running)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("[yellow]Trucking System[/]")
                    .PageSize(10)
                    .AddChoices("Manage Trucks", "Manage Drivers", "Manage Loads", "Maintenance Record", "Fuel Expenses", "View Reports", "Exit")
                );

                switch (choice)
                {
                    case "Manage Trucks":
                        Console.Clear();
                        TruckManagement MT = new TruckManagement();
                        MT.ManageTrucks();
                        break;

                    case "Manage Drivers":

                        break;

                    case "Manage Loads":
                        LoadManagement LM = new LoadManagement();
                        LM.ManageLoads();
                        break;

                    case "Maintenance Record":
                        //ManageLoads();
                        break;

                    case "Fuel Expenses":
                        //ManageLoads();
                        break;

                    case "View Reports":
                        //ViewReports();
                        break;

                    case "Exit":
                        running = false;
                        break;
                }
            }
        }
    }
}