using System;
using System.Collections.Generic;
//Section B Question 1
namespace EmfuleniMunicipalityApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            Console.Write("How many residents do you want to register? ");
            int residentCount = int.Parse(Console.ReadLine());

            List<Resident> residents = new List<Resident>();

            for (int i = 1; i <= residentCount; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Resident {i} ---");
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string accNum = Console.ReadLine();

                Console.Write("Monthly Utility Usage (kWh or litres): ");
                double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name, address, accNum, usage));
            }

            Console.WriteLine();
            Console.Write("How many service requests do you want to log? ");
            int requestCount = int.Parse(Console.ReadLine());

            UtilitiesManager manager = new UtilitiesManager();

            for (int i = 1; i <= requestCount; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Service Request {i} ---");
                Console.Write($"Select resident by number (1 to {residentCount}): ");

                int residentIndex = int.Parse(Console.ReadLine()) - 1;
                Resident selectedResident = residents[residentIndex];

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                string type = Console.ReadLine();

                Console.Write("Priority Level (1-5): ");
                int priority = int.Parse(Console.ReadLine());

                Console.Write("Severity Level (1-10): ");
                int severity = int.Parse(Console.ReadLine());

                Console.Write("Estimated Resolution Hours: ");
                double hours = double.Parse(Console.ReadLine());

                ServiceRequest newRequest = new ServiceRequest(selectedResident, type, priority, severity, hours);
                manager.AddRequest(newRequest);
            }

            manager.ProcessRequests();
            manager.GenerateFinalSummary();

            Console.ReadLine();
        }
    }
}