using System;
using Spectre.Console;

namespace ManageTrucks
{
    public class TruckManagement
    {
        public void ManageTrucks()
        {
            bool inTruckMenu = true;
            while (inTruckMenu)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("[yellow] Manage Trucks[/]")
                    .AddChoices("Add Truck", "Remove Truck", "Update Truck", "Change Truck Status", "View All Trucks", "Search Truck", "Return to Main Menu")
                );

                switch (choice)
                {
                    case "Add Truck":
                        AddTruck();
                        break;

                    case "Remove Truck":
                        RemoveTruck();
                        break;

                    case "UpdateTruck":
                        UpdateTruck();
                        break;

                    case "ChangeTruckStatus":
                        ChangeTruckStatus();
                        break;

                    case "ViewAllTrucks":
                        ViewAllTrucks();
                        break;

                    case "SearchTruck":
                        SearchTruck();
                        break;

                    case "Return to Main Menu":
                        inTruckMenu = false;
                        break;
                }
            }
        }
        public void AddTruck()
        {
            AnsiConsole.WriteLine("Adding Truck");
        }
        public void RemoveTruck()
        {
            AnsiConsole.WriteLine("Removing Truck");
        }

        public void UpdateTruck()
        {
            AnsiConsole.WriteLine("Updating Truck");
        }

        public void ChangeTruckStatus()
        {
            AnsiConsole.WriteLine("Change Truck Status");
        }
        public void ViewAllTrucks()
        {
            AnsiConsole.WriteLine("View All Trucks");
        }

        public void SearchTruck()
        {
            AnsiConsole.WriteLine("Search Truck");
        }
    }
}