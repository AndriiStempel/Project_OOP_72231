using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class BookingManager
    {
        private FlightService flightService;
        private PassengerService passengerService;
        private BookingService bookingService;

        public BookingManager()
        {
            flightService = new FlightService();
            passengerService = new PassengerService();
            bookingService = new BookingService();
        }

        // Wyszukiwanie lotów z filtrami
        public List<Flight> SearchFlights(string departureCountry, string destinationCountry,
                                         DateTime? departureDate, decimal? maxPrice)
        {
            List<Flight> flights = flightService.GetAllFlights();

            if (!string.IsNullOrEmpty(departureCountry))
            {
                flights = DepartureCountryFilter.Filter(flights, departureCountry);
            }

            if (!string.IsNullOrEmpty(destinationCountry))
            {
                flights = DestinationCountryFilter.Filter(flights, destinationCountry);
            }

            if (departureDate != null)
            {
                flights = DepartureDateFilter.FilterByDate(flights, departureDate.Value);
            }

            if (maxPrice != null)
            {
                flights = PriceFilter.FilterByMaxPrice(flights, maxPrice.Value);
            }

            return flights;
        }

        // Tworzenie rezerwacji
        public void MakeBooking(int passengerId, int flightId)
        {
            string seatNumber = GenerateSeatNumber();

            Booking booking = new Booking();
            booking.PassengerId = passengerId;
            booking.FlightId = flightId;
            booking.SeatNumber = seatNumber;

            bookingService.CreateBooking(booking);
        }

        // Wyświetlanie wszystkich rezerwacji
        public void ShowAllBookings()
        {
            List<Booking> bookings = bookingService.GetAllBookings();

            if (bookings.Count == 0)
            {
                Console.WriteLine("Brak rezerwacji.");
                return;
            }

            Console.WriteLine("\n========== WSZYSTKIE REZERWACJE ==========");
            for (int i = 0; i < bookings.Count; i++)
            {
                Console.WriteLine($"\n--- Rezerwacja #{bookings[i].ReservationId} ---");
                bookings[i].DisplayInfo();
            }
        }

        // Wyświetlanie rezerwacji pasażera
        public void ShowPassengerBookings(int passengerId)
        {
            List<Booking> bookings = bookingService.GetBookingsByPassengerId(passengerId);

            if (bookings.Count == 0)
            {
                Console.WriteLine("Ten pasażer nie ma rezerwacji.");
                return;
            }

            Console.WriteLine($"\n========== REZERWACJE PASAŻERA ID:{passengerId} ==========");
            for (int i = 0; i < bookings.Count; i++)
            {
                Console.WriteLine($"\n--- Rezerwacja #{bookings[i].ReservationId} ---");
                bookings[i].DisplayInfo();
            }
        }

        // Anulowanie rezerwacji
        public void CancelBooking(int reservationId)
        {
            bookingService.DeleteBooking(reservationId);
        }

        // Generowanie numeru miejsca
        private string GenerateSeatNumber()
        {
            Random random = new Random();
            int row = random.Next(1, 40);
            char seat = (char)('A' + random.Next(0, 6));
            return row.ToString() + seat;
        }
    }
}
