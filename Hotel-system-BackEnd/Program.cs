using Hotel_system_BackEnd.Models;
using System.Collections.Generic;

namespace Hotel_system_BackEnd
{
    internal class Program
    {

        public static void Registorguest(List<Guest> guests)
        {

            //user input data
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

            //system generated room id
            int guestId = int.Parse(Console.ReadLine());
            
            //Add guest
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

        public static void ViewAllRoomAvailable(List<Room> rooms)
        {
            //search to see all available room in the list
            var roomsAvailable = context.rooms.Where(r => r.isAvailable);

            //check if any room available (retuen false / true ) -- validation
            if (!roomsAvailable.Any())
            {
                Console.WriteLine("No rooms available");
                return;
            }

            // if room available print details
            foreach (Room room in roomsAvailable)
            {
                Console.WriteLine($"Room id : {room.roomId} | Room Number: {room.roomNumber}|" +
                    $"Room type : {room.roomType} | Floor number: {room.floorNumber} | " +
                    $"Night price : {room.nightlyPrice} | Status : {room.isAvailable}");
            }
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
                Console.WriteLine("2. View all rooms available");

                switch(option)
                {
                    case 1: Registorguest(context.guests); break;
                    case 2: ViewAllRoomAvailable(context.rooms); break;


                }

            }
        }
    }
}
