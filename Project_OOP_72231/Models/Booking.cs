using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class Booking
    {
        public int ReservationId;
        public int PassengerId;
        public int FlightId;
        public DateTime ReservationDate;
        public string SeatNumber;
        public string Status;

        public Passenger Passenger;
        public Flight Flight;

        public Booking()
        {
            ReservationDate = DateTime.Now;
            Status = "Potwierdzona";
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID Rezerwacji: {ReservationId}");
            if (Passenger != null)
            {
                Console.WriteLine($"Pasażer: {Passenger.GetFullName()}");
            }
            if (Flight != null)
            {
                Console.WriteLine($"Lot: {Flight.FlightNumber}");
            }
            Console.WriteLine($"Numer miejsca: {SeatNumber}");
            Console.WriteLine($"Data rezerwacji: {ReservationDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Status: {Status}");
        }
    }
}
