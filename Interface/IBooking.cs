using Testconsole.Models;
using System.Collections.Generic;

namespace Testconsole.Interface
{
    public interface IBookingRepository
    {
        void Add(Booking booking);
        List<Booking> GetAll();
    }

    public interface IBookingService
    {
        void CreateBooking(Booking booking);
        List<Booking> GetBookings();
    }
}
