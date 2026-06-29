using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_system_BackEnd.Models
{
    public class Room
    {
        public int roomId {  get; set; }//system generated
        public string roomNumber { get; set; } //user input select from list

        public string roomType { get; set; } //user input select from list

        public int floorNumber { get; set; } //user input select from list

        public decimal nightlyPrice { get; set; } // user input select from list
        public bool isAvailable { get; set; } // default value
    }
}
