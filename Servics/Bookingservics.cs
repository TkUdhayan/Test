using Testconsole.Interface;
using Testconsole.Models;
using System.Collections.Generic;

namespace Testconsole.Servics
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repository;

        public BookingService(IBookingRepository repository)
        {
            _repository = repository;
        }

        public void CreateBooking(Booking booking)
        {
            _repository.Add(booking);
        }

        public List<Booking> GetBookings()
        {
            return _repository.GetAll();
        }
    }
}
