using FMMS.Enums;
using FMMS.Models;
using FMMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMMS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            CustomerService customerService = new CustomerService();
            TechnicianService technicianService = new TechnicianService();
            RequestService requestService = new RequestService();

            while (true)
            {
                Console.WriteLine("\n===== FMMS =====");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Add Technician");
                Console.WriteLine("3. Create Request");
                Console.WriteLine("4. View Customers");
                Console.WriteLine("5. View Technicians");
                Console.WriteLine("6. View Requests");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Customer customer = new Customer();

                        Console.Write("ID: ");
                        customer.Id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        customer.FullName = Console.ReadLine();

                        Console.Write("Phone: ");
                        customer.PhoneNumber = Console.ReadLine();

                        Console.Write("Address: ");
                        customer.Address = Console.ReadLine();

                        Console.WriteLine(customerService.AddCustomer(customer)
                            ? "Customer added."
                            : "Invalid customer.");
                        break;

                    case "2":
                        Technician technician = new Technician();

                        Console.Write("ID: ");
                        technician.Id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        technician.FullName = Console.ReadLine();

                        Console.WriteLine("Specialization: 0 Electrical, 1 Plumbing, 2 HVAC");
                        technician.Specialization =
                            (MaintenanceServiceType)int.Parse(Console.ReadLine());

                        Console.Write("Hourly Rate: ");
                        technician.HourlyRate = decimal.Parse(Console.ReadLine());

                        Console.WriteLine(technicianService.AddTechnician(technician)
                            ? "Technician added."
                            : "Invalid technician.");
                        break;

                    case "4":
                        foreach (Customer item in DataStore.Customers)
                            Console.WriteLine($"{item.Id} - {item.FullName}");
                        break;

                    case "5":
                        foreach (Technician item in DataStore.Technicians)
                            Console.WriteLine($"{item.Id} - {item.FullName}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
