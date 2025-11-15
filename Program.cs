using System;
using Testconsole.Controllers;
using Testconsole.Interface;
using Testconsole.Repository;
using Testconsole.Servics;

namespace Testconsole
{
    public class Program
    {
        static void Main(string[] args)
        {
            IBookingRepository repo = new BookingRepository();
            IBookingService service = new BookingService(repo);
            BookingController controller = new BookingController(service);

            while (true)
            {
                Console.WriteLine("\n--- Train Booking System ---");
                Console.WriteLine("1. Add Booking");
                Console.WriteLine("2. Show All Bookings");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        controller.AddBooking();
                        break;
                    case "2":
                        controller.ShowBookings();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
