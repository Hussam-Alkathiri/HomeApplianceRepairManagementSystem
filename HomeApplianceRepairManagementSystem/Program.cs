using HomeApplianceRepairManagementSystem.System.Context;
using HomeApplianceRepairManagementSystem.System.Enums;
using HomeApplianceRepairManagementSystem.System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HomeApplianceRepairManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Home Appliance Repair Management System ===");
                Console.WriteLine("1. Manage Customers");
                Console.WriteLine("2. Manage Technicians");
                Console.WriteLine("3. Manage Repair Orders");
                Console.WriteLine("4. Reports");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine())
                {
                    case "1": CustomerMenu(); break;
                    case "2": TechnicianMenu(); break;
                    case "3": RepairOrderMenu(); break;
                    case "4": ReportsMenu(); break;
                    case "5": return;
                    default: Console.WriteLine("Invalid choice!"); Console.ReadKey(); break;
                }
            }
        }

        // ================= Customer Menu =================
        public static void CustomerMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Manage Customers ---");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Edit Customer");
                Console.WriteLine("3. Delete Customer");
                Console.WriteLine("4. List Customers");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1": AddCustomer(); break;
                    case "2": EditCustomer(); break;
                    case "3": DeleteCustomer(); break;
                    case "4": ListCustomers(); break;
                    case "5": return;
                    default: Console.WriteLine("Invalid choice!"); Console.ReadKey(); break;
                }
            }
        }

        public static void AddCustomer()
        {
            using var _context = new ApplicationDbContext();
            Console.Write("Name: "); string name = Console.ReadLine();
            Console.Write("Phone: "); string phone = Console.ReadLine();
            Console.Write("Address: "); string address = Console.ReadLine();

            _context.Customers.Add(new Customer { Name = name, Phone = phone, Address = address });
            _context.SaveChanges();
            Console.WriteLine("Customer added successfully!"); Console.ReadKey();
        }

        public static void EditCustomer()
        {
            using var _context = new ApplicationDbContext();
            ListCustomers();
            Console.Write("Customer ID to edit: ");
            int id = int.Parse(Console.ReadLine());
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                Console.Write("New Name: "); customer.Name = Console.ReadLine();
                Console.Write("New Phone: "); customer.Phone = Console.ReadLine();
                Console.Write("New Address: "); customer.Address = Console.ReadLine();
                _context.SaveChanges();
                Console.WriteLine("Customer updated!");
            }
            else Console.WriteLine("Customer not found!");
            Console.ReadKey();
        }

        public static void DeleteCustomer()
        {
            using var _context = new ApplicationDbContext();
            ListCustomers();
            Console.Write("Customer ID to delete: ");
            int id = int.Parse(Console.ReadLine());
            var customer = _context.Customers.Include(c => c.RepairOrders).FirstOrDefault(c => c.CustomerId == id);
            if (customer != null)
            {
                if (!customer.RepairOrders.Any())
                {
                    _context.Customers.Remove(customer);
                    _context.SaveChanges();
                    Console.WriteLine("Customer deleted!");
                }
                else Console.WriteLine("Cannot delete: has repair orders!");
            }
            else Console.WriteLine("Customer not found!");
            Console.ReadKey();
        }

        public static void ListCustomers()
        {
            using var _context = new ApplicationDbContext();
            var customers = _context.Customers.ToList();
            Console.WriteLine("--- Customers ---");
            foreach (var c in customers)
                Console.WriteLine($"ID: {c.CustomerId}, Name: {c.Name}, Phone: {c.Phone}, Address: {c.Address}");
            Console.ReadKey();
        }

        // ================= Technician Menu =================
        public static void TechnicianMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Manage Technicians ---");
                Console.WriteLine("1. Add Technician");
                Console.WriteLine("2. Edit Technician");
                Console.WriteLine("3. Delete Technician");
                Console.WriteLine("4. List Technicians");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1": AddTechnician(); break;
                    case "2": EditTechnician(); break;
                    case "3": DeleteTechnician(); break;
                    case "4": ListTechnicians(); break;
                    case "5": return;
                    default: Console.WriteLine("Invalid choice!"); Console.ReadKey(); break;
                }
            }
        }

        public static void AddTechnician()
        {
            using var _context = new ApplicationDbContext();
            Console.Write("Name: "); string name = Console.ReadLine();
            Console.Write("Phone: "); string phone = Console.ReadLine();
            Console.Write("Specialty: "); string specialty = Console.ReadLine();

            _context.Technicians.Add(new Technician { Name = name, Phone = phone, Specialty = specialty });
            _context.SaveChanges();
            Console.WriteLine("Technician added!"); Console.ReadKey();
        }

        public static void EditTechnician()
        {
            using var _context = new ApplicationDbContext();
            ListTechnicians();
            Console.Write("Technician ID to edit: ");
            int id = int.Parse(Console.ReadLine());
            var tech = _context.Technicians.Find(id);
            if (tech != null)
            {
                Console.Write("New Name: "); tech.Name = Console.ReadLine();
                Console.Write("New Phone: "); tech.Phone = Console.ReadLine();
                Console.Write("New Specialty: "); tech.Specialty = Console.ReadLine();
                _context.SaveChanges();
                Console.WriteLine("Technician updated!");
            }
            else Console.WriteLine("Technician not found!");
            Console.ReadKey();
        }

        public static void DeleteTechnician()
        {
            using var _context = new ApplicationDbContext();
            ListTechnicians();
            Console.Write("Technician ID to delete: ");
            int id = int.Parse(Console.ReadLine());
            var tech = _context.Technicians.Include(t => t.RepairOrders).FirstOrDefault(t => t.TechnicalId == id);
            if (tech != null)
            {
                if (!tech.RepairOrders.Any())
                {
                    _context.Technicians.Remove(tech);
                    _context.SaveChanges();
                    Console.WriteLine("Technician deleted!");
                }
                else Console.WriteLine("Cannot delete: has orders!");
            }
            else Console.WriteLine("Technician not found!");
            Console.ReadKey();
        }

        public static void ListTechnicians()
        {
            using var _context = new ApplicationDbContext();
            var techs = _context.Technicians.ToList();
            Console.WriteLine("--- Technicians ---");
            foreach (var t in techs)
                Console.WriteLine($"ID: {t.TechnicalId}, Name: {t.Name}, Phone: {t.Phone}, Specialty: {t.Specialty}");
            Console.ReadKey();
        }

        // ================= Repair Orders Menu =================
        public static void RepairOrderMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Manage Repair Orders ---");
                Console.WriteLine("1. Create Order");
                Console.WriteLine("2. Assign Technician");
                Console.WriteLine("3. Change Status");
                Console.WriteLine("4. Complete Order");
                Console.WriteLine("5. Cancel Order");
                Console.WriteLine("6. List Orders");
                Console.WriteLine("7. Back");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1": CreateRepairOrder(); break;
                    case "2": AssignTechnicianToOrder(); break;
                    case "3": ChangeOrderStatus(); break;
                    case "4": CompleteOrder(); break;
                    case "5": CancelOrder(); break;
                    case "6": ListRepairOrders(); break;
                    case "7": return;
                    default: Console.WriteLine("Invalid choice!"); Console.ReadKey(); break;
                }
            }
        }

        public static void CreateRepairOrder()
        {
            using var _context = new ApplicationDbContext();
            ListCustomers();
            Console.Write("Customer ID: "); int customerId = int.Parse(Console.ReadLine());
            Console.Write("Appliance Type: "); string appliance = Console.ReadLine();
            Console.Write("Problem Description: "); string problem = Console.ReadLine();

            _context.RepairOrders.Add(new RepairOrder
            {
                CustomerId = customerId,
                ApplianceType = appliance,
                ProblemDescription = problem,
                RequestDate = DateTime.Now,
                Status = OrderStatus.Pending
            });
            _context.SaveChanges();
            Console.WriteLine("Repair order created!"); Console.ReadKey();
        }

        public static void AssignTechnicianToOrder()
        {
            using var _context = new ApplicationDbContext();
            ListRepairOrders();
            Console.Write("Order ID: "); int orderId = int.Parse(Console.ReadLine());
            ListTechnicians();
            Console.Write("Technician ID: "); int techId = int.Parse(Console.ReadLine());

            var order = _context.RepairOrders.Find(orderId);
            if (order != null)
            {
                order.TechnicianId = techId;
                order.Status = OrderStatus.Assigned;
                _context.SaveChanges();
                Console.WriteLine("Technician assigned!"); Console.ReadKey();
            }
        }

        public static void ChangeOrderStatus()
        {
            using var _context = new ApplicationDbContext();
            ListRepairOrders();
            Console.Write("Order ID: "); int orderId = int.Parse(Console.ReadLine());
            Console.WriteLine("Status: 0-Pending, 1-Assigned, 2-InProgress, 3-Completed, 4-Cancelled");
            OrderStatus status = (OrderStatus)int.Parse(Console.ReadLine());

            var order = _context.RepairOrders.Find(orderId);
            if (order != null)
            {
                order.Status = status;
                _context.SaveChanges();
                Console.WriteLine("Order status updated!"); Console.ReadKey();
            }
        }

        public static void CompleteOrder()
        {
            using var _context = new ApplicationDbContext();
            ListRepairOrders();
            Console.Write("Order ID to complete: "); int orderId = int.Parse(Console.ReadLine());
            Console.Write("Parts Cost: "); double parts = double.Parse(Console.ReadLine());
            Console.Write("Service Cost: "); double service = double.Parse(Console.ReadLine());

            var order = _context.RepairOrders.Find(orderId);
            if (order != null)
            {
                order.PartsCost = parts;
                order.ServiceCost = service;
                order.Status = OrderStatus.Completed;

                _context.Invoices.Add(new Invoice
                {
                    RepairOrderId = orderId,
                    PartsCost = parts,
                    ServiceCost = service,
                    InvoiceDate = DateTime.Now
                });
                _context.SaveChanges();
                Console.WriteLine("Order completed and invoice generated!"); Console.ReadKey();
            }
        }

        public static void CancelOrder()
        {
            using var _context = new ApplicationDbContext();
            ListRepairOrders();
            Console.Write("Order ID to cancel: "); int orderId = int.Parse(Console.ReadLine());
            var order = _context.RepairOrders.Find(orderId);
            if (order != null)
            {
                order.Status = OrderStatus.Cancelled;
                _context.SaveChanges();
                Console.WriteLine("Order cancelled!"); Console.ReadKey();
            }
        }

        public static void ListRepairOrders()
        {
            using var _context = new ApplicationDbContext();
            var orders = _context.RepairOrders.Include(o => o.Customer).Include(o => o.Technician).ToList();
            Console.WriteLine("--- Repair Orders ---");
            foreach (var o in orders)
                Console.WriteLine($"ID: {o.RepairOrderId}, Customer: {o.Customer?.Name}, Appliance: {o.ApplianceType}, Status: {o.Status}, Technician: {o.Technician?.Name}");
            Console.ReadKey();
        }

        // ================= Reports Menu =================
        public static void ReportsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Reports ---");
                Console.WriteLine("1. Orders by Status");
                Console.WriteLine("2. Orders by Technician");
                Console.WriteLine("3. Orders by Date");
                Console.WriteLine("4. Back");
                Console.Write("Select: ");

                switch (Console.ReadLine())
                {
                    case "1": ReportOrdersByStatus(); break;
                    case "2": ReportOrdersByTechnician(); break;
                    case "3": ReportOrdersByDate(); break;
                    case "4": return;
                    default: Console.WriteLine("Invalid choice!"); Console.ReadKey(); break;
                }
            }
        }

        public static void ReportOrdersByStatus()
        {
            using var _context = new ApplicationDbContext();
            var report = _context.RepairOrders.GroupBy(o => o.Status).Select(g => new { Status = g.Key, Count = g.Count() }).ToList();
            Console.WriteLine("--- Orders by Status ---");
            foreach (var r in report) Console.WriteLine($"{r.Status}: {r.Count}");
            Console.ReadKey();
        }

        public static void ReportOrdersByTechnician()
        {
            using var _context = new ApplicationDbContext();
            var report = _context.Technicians.Include(t => t.RepairOrders).ToList();
            Console.WriteLine("--- Orders by Technician ---");
            foreach (var t in report) Console.WriteLine($"{t.Name} ({t.Specialty}): {t.RepairOrders.Count} orders");
            Console.ReadKey();
        }

        public static void ReportOrdersByDate()
        {
            using var _context = new ApplicationDbContext();
            Console.Write("Start Date (yyyy-MM-dd): "); DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("End Date (yyyy-MM-dd): "); DateTime end = DateTime.Parse(Console.ReadLine());

            var orders = _context.RepairOrders.Where(o => o.RequestDate.Date >= start.Date && o.RequestDate.Date <= end.Date)
                                              .Include(o => o.Customer)
                                              .Include(o => o.Technician)
                                              .ToList();
            Console.WriteLine("--- Orders by Date ---");
            foreach (var o in orders) Console.WriteLine($"ID: {o.RepairOrderId}, Customer: {o.Customer?.Name}, Status: {o.Status}, Date: {o.RequestDate.ToShortDateString()}");
            Console.ReadKey();
        }
    }
}
