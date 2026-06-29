using Hotel_system_BackEnd.Models;
using System.Collections.Generic;

namespace Hotel_system_BackEnd
{
    internal class Program
    {

        public static void Registorguest(List<Guest> guests)
        {
            Console.WriteLine("Enter guest name");
            string guestName = Console.ReadLine();

            Console.WriteLine("Enter guest phone");
            string guestPhone = Console.ReadLine();

            Console.WriteLine("Enter guest Email");
            string guestEmail = Console.ReadLine();

            Console.WriteLine("Enter guest nationality");
            string guestNationality = Console.ReadLine();

            Console.WriteLine("Enter the registration Date");
            string registrationDate = Console.ReadLine();

            int guestId = int.Parse(Console.ReadLine());

            context.guests.Add
                (new Guest
                {
                    guestId = guestId,
                    guestName = guestName,
                    guestPhone = guestPhone,
                    guestEmail = guestEmail,
                    guestNationality = guestNationality,
                    registrationDate = registrationDate
                });

            Console.WriteLine($"Guest registor successflly , gustId : {guestId}");
        }

          public static HotelContext context = new HotelContext()
        {
            bookings = new List<Booking>(),
            checkInRecords = new List<CheckInRecord>(),
            guests = new List<Guest>(),
            rooms = new List<Room>(),
        };
        static void Main(string[] args)
        {
            bool exit = false;
            int option = int.Parse(Console.ReadLine());

            while(exit == false)
            {
                Console.WriteLine("1. Registor guest");

                switch(option)
                {
                    case 1: Registorguest(context.guests); break;
                        
                }

            }
        }
    }
}
