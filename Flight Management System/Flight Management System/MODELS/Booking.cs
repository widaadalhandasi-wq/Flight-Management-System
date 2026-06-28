using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.MODELS
{
    public class Booking
    {

        public int bookingId { get; set; }           // [System Generated]
        public int passengerId { get; set; }         // user input // [From List]
        public int flightId { get; set; }            // user input //[From List]
        public string seatNumber { get; set; }       // [Calculated / User Input]
        public string bookingDate { get; set; }      //   [System Generated]
        public decimal totalPrice { get; set; }      // [Calculated] ---ticket price
        public string status { get; set; }            // [Default Value]  =>  | Cancelled

    }
}
