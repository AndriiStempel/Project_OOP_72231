using System;


namespace SystemRezerwacjiMiejsc
{
    public class Flight
    {
        public int FlightId;
        public string FlightNumber;
        public string DepartureCountry;
        public string DestinationCountry;
        public string DepartureAirport;
        public string DestinationAirport;
        public DateTime DepartureDate;
        public DateTime ArrivalDate;
        public decimal Price;
        public int AvailableSeats;
        public string FlightClass;

        public Flight()
        {
        }

        public void DisplayInfo()
        {
            TimeSpan duration = ArrivalDate - DepartureDate;
            Console.WriteLine($"[{FlightNumber}] {DepartureAirport} → {DestinationAirport}");
            Console.WriteLine($"  Wylot: {DepartureDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Przylot: {ArrivalDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Czas lotu: {duration.Hours}h {duration.Minutes}m");
            Console.WriteLine($"  Cena: {Price} PLN");
            Console.WriteLine($"  Dostępne miejsca: {AvailableSeats}");
            Console.WriteLine($"  Klasa: {FlightClass}");
        }
    }
}