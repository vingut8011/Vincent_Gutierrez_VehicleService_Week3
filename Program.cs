// Vincent Y. Gutierrez
// 11/24/2025
// Course Project – Week 3 Class Implementation
// File: Program.cs
// Description: Console UI for the Vehicle Service Management System.
//              Implements the main menu and uses the domain classes
//              to manage vehicles and their service histories in memory.

using System;
using System.Globalization;

public class Program
{
    private static Garage garage = new Garage();

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool exitRequested = false;

        while (!exitRequested)
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine(" Vehicle Service Management System");
            Console.WriteLine("==============================================");
            Console.WriteLine("1) Add Vehicle");
            Console.WriteLine("2) View All Vehicles");
            Console.WriteLine("3) View Vehicle Details & Service History");
            Console.WriteLine("4) Record Service Event");
            Console.WriteLine("5) Update Vehicle or Service Record");
            Console.WriteLine("6) Delete Vehicle or Service Record");
            Console.WriteLine("7) Quit the Application");
            Console.WriteLine("==============================================");

            int choice = ReadInt("Select an option (1-7): ", 1, 7);

            Console.Clear();

            switch (choice)
            {
                case 1:
                    AddVehicle();
                    break;
                case 2:
                    ViewAllVehicles();
                    break;
                case 3:
                    ViewVehicleDetails();
                    break;
                case 4:
                    RecordServiceEvent();
                    break;
                case 5:
                    UpdateVehicleMenu();
                    break;
                case 6:
                    DeleteVehicleMenu();
                    break;
                case 7:
                    exitRequested = true;
                    Console.WriteLine("Exiting application. Goodbye!");
                    break;
            }

            if (!exitRequested)
            {
                Console.WriteLine();
                Console.Write("Press ENTER to return to the main menu...");
                Console.ReadLine();
            }
        }
    }

    // ---------- Menu Handlers ----------

    private static void AddVehicle()
    {
        Console.WriteLine("Add Vehicle");
        Console.WriteLine("-----------");
        Console.WriteLine("1) Passenger Car");
        Console.WriteLine("2) Truck");
        int typeChoice = ReadInt("Select vehicle type (1-2): ", 1, 2);

        int id = ReadInt("Enter Vehicle ID (integer): ", 1, int.MaxValue);
        string make = ReadNonEmpty("Enter Make: ");
        string model = ReadNonEmpty("Enter Model: ");
        int year = ReadInt("Enter Year (e.g., 2018): ", 1900, DateTime.Now.Year + 1);
        int mileage = ReadInt("Enter Mileage (miles): ", 0, int.MaxValue);

        if (typeChoice == 1)
        {
            int seats = ReadInt("Enter Seating Capacity: ", 1, 20);
            var car = new PassengerCar(id, make, model, year, mileage, seats);
            garage.AddVehicle(car);
            Console.WriteLine("\nPassenger car added successfully.");
        }
        else
        {
            int towing = ReadInt("Enter Towing Capacity (lbs): ", 0, int.MaxValue);
            int bedLength = ReadInt("Enter Bed Length (feet): ", 0, 30);
            var truck = new Truck(id, make, model, year, mileage, towing, bedLength);
            garage.AddVehicle(truck);
            Console.WriteLine("\nTruck added successfully.");
        }
    }

    private static void ViewAllVehicles()
    {
        Console.WriteLine("List of Vehicles");
        Console.WriteLine("----------------");

        var vehicles = garage.GetAllVehicles();

        if (vehicles.Count == 0)
        {
            Console.WriteLine("No vehicles are currently stored.");
            return;
        }

        Console.WriteLine("ID   Year   Make       Model");
        Console.WriteLine("-----------------------------------");

        foreach (var v in vehicles)
        {
            Console.WriteLine(
                $"{v.VehicleId,-4} {v.Year,-6} {v.Make,-10} {v.Model}");
        }
    }

    private static void ViewVehicleDetails()
    {
        Console.WriteLine("View Vehicle Details & Service History");
        Console.WriteLine("--------------------------------------");

        int id = ReadInt("Enter Vehicle ID: ", 1, int.MaxValue);
        var vehicle = garage.FindVehicleById(id);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found.");
            return;
        }

        PrintDetails(vehicle);
    }

    private static void RecordServiceEvent()
    {
        Console.WriteLine("Record Service Event");
        Console.WriteLine("--------------------");

        int id = ReadInt("Enter Vehicle ID: ", 1, int.MaxValue);
        var vehicle = garage.FindVehicleById(id);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found.");
            return;
        }

        DateTime date = ReadDate("Enter Service Date (YYYY-MM-DD): ");
        string description = ReadNonEmpty("Enter Description of work: ");
        decimal cost = ReadDecimal("Enter Cost (e.g., 89.99): ", 0m, 1000000m);
        int odometer = ReadInt("Enter Odometer Reading (miles): ", 0, int.MaxValue);

        var record = new ServiceRecord(id, date, description, cost, odometer);
        vehicle.AddServiceRecord(record);
        vehicle.UpdateMileage(odometer);

        Console.WriteLine("\nService record added.");
    }

    private static void UpdateVehicleMenu()
    {
        Console.WriteLine("Update Vehicle or Service Record");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("1) Update Vehicle Mileage");
        Console.WriteLine("2) (Reserved) Update Service Record – DB coming in Week 4");
        int choice = ReadInt("Select option (1-2): ", 1, 2);

        if (choice == 1)
        {
            int id = ReadInt("Enter Vehicle ID: ", 1, int.MaxValue);
            var vehicle = garage.FindVehicleById(id);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            int newMileage = ReadInt("Enter new mileage (must be >= current): ", 0, int.MaxValue);
            vehicle.UpdateMileage(newMileage);
            Console.WriteLine("Mileage updated.");
        }
        else
        {
            Console.WriteLine("Service record update will be implemented with SQLite in Week 4.");
        }
    }

    private static void DeleteVehicleMenu()
    {
        Console.WriteLine("Delete Vehicle or Service Record");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("1) Delete Vehicle");
        Console.WriteLine("2) (Reserved) Delete Service Record – DB coming in Week 4");
        int choice = ReadInt("Select option (1-2): ", 1, 2);

        if (choice == 1)
        {
            int id = ReadInt("Enter Vehicle ID to delete: ", 1, int.MaxValue);
            var vehicle = garage.FindVehicleById(id);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            garage.Vehicles.Remove(vehicle);
            Console.WriteLine("Vehicle deleted from garage.");
        }
        else
        {
            Console.WriteLine("Service record deletion will be implemented in Week 4.");
        }
    }

    // ---------- Helper Methods ----------

    private static void PrintDetails(IPrintable printable)
    {
        Console.WriteLine(printable.ToDisplayString());
    }

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Please enter a valid integer between {min} and {max}.");
        }
    }

    private static decimal ReadDecimal(string prompt, decimal min, decimal max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture,
                                 out decimal value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Please enter a valid amount between {min} and {max}.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (DateTime.TryParse(input, out DateTime date))
                return date;

            Console.WriteLine("Please enter a valid date (e.g., 2024-03-10).");
        }
    }
}

