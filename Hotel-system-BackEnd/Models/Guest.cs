using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_system_BackEnd.Models
{
    public class Guest
    {

        public int guestId { get; set; } //system generated primary key
        public string guestName { get; set; } //user input
        public string guestPhone { get; set; } //user input
        public string guestEmail { get; set; } //user input
        public string guestNationality { get; set; } //user input
        public string registrationDate { get; set; } //system generated


    }
}
