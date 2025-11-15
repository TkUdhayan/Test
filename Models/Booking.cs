using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testconsole.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }
        public string TrainName { get; set; }
        public int TrainNo { get; set; }
        public DateTime JourneyDate { get; set; }
    }
}
