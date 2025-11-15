using Testconsole.Interface;
using Testconsole.Models;
using System;
namespace Testconsole.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        public void AddBooking()
        {
            Console.Write("Enter Passenger Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Train Name: ");
            string train = Console.ReadLine();

            Console.Write("Enter Train Number: ");
            int trainNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Journey Date (yyyy-mm-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            var booking = new Booking { PassengerName = name, TrainName = train, JourneyDate = date };
            _service.CreateBooking(booking);

            Console.WriteLine("Booking created successfully!");
        }

        public void ShowBookings()
        {
            var bookings = _service.GetBookings();
            Console.WriteLine("\n--- Booking List ---");
            foreach (var b in bookings)
            {
                Console.WriteLine($"Passenger: {b.PassengerName},  TrainNo: {b.TrainNo}, Train: {b.TrainName}, Date: {b.JourneyDate.ToShortDateString()}");
            }
        }
    }
}
