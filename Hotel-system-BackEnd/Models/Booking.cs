using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_system_BackEnd.Models
{
    public class Booking
    {
        public int bookingId {  get; set; } // system generated

        public int guestId { get; set; } // user input select from list

        public int roomId { get; set; } // user input select from list 

        public string checkInDate { get; set; } // user input select from list
        public string checkOutDate { get; set; } //user input select from list 

        public int numberOfNights { get; set; } // user input 

        public decimal totalPrice { get; set; } //calculate from the number of night and the room nightly Price

        public string status { get; set; } //default value
    }
}
