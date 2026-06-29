using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_system_BackEnd.Models
{
    public class CheckInRecord
    {
        public int recordId {  get; set; } //system generated
        public int bookingId { get; set; } //user select from the list 

        public int guestId { get; set; } //user select from the list 

        public int roomId { get; set; } //user select from the list 

        public string actualCheckIn {  get; set; } // user select from the list 

        public string actualCheckOut { get; set; } //user select from the list 

        public decimal finalAmount { get; set; } // calculated
    }
}
