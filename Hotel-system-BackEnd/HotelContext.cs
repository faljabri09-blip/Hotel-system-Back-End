using Hotel_system_BackEnd.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_system_BackEnd
{
    public class HotelContext
    {
        public List<Booking> bookings {  get; set; }
        public List<CheckInRecord> checkInRecords { get; set; }
        public List<Guest> guests { get; set; }
        public List<Room> rooms { get; set; }
        
    }
}
