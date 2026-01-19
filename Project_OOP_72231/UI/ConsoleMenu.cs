using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class ConsoleMenu
    {
        private FlightService flightService;
        private PassengerService passengerService;
        private BookingService bookingService;
        private BookingManager bookingManager;

        public ConsoleMenu()
        {
            flightService = new FlightService();
            passengerService = new PassengerService();
            bookingService = new BookingService();
            bookingManager = new BookingManager();
        }

        public void ShowMainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("========================================");
                Console.WriteLine(" SYSTEM REZERWACJI MIEJSC W SAMOLOTACH");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Wyszukaj i wyświetl loty");
                Console.WriteLine("2. Zarezerwuj miejsce");
                Console.WriteLine("3. Moje rezerwacje");
                Console.WriteLine("4. Anuluj rezerwację");
                Console.WriteLine("0. Wyjście");
                Console.WriteLine("========================================");
                Console.Write("Wybierz opcję: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    SearchAndShowFlights();
                }
                else if (choice == "2")
                {
                    MakeReservation();
                }
                else if (choice == "3")
                {
                    ShowMyReservations();
                }
                else if (choice == "4")
                {
                    CancelMyReservation();
                }
                else if (choice == "0")
                {
                    exit = true;
                    Console.WriteLine("\nDziękujemy za skorzystanie z systemu!");
                }
                else
                {
                    Console.WriteLine("\nNieprawidłowy wybór!");
                }
            }
        }

        private void SearchAndShowFlights()
        {
            Console.WriteLine("\n========== WYSZUKIWANIE LOTÓW ==========");
            Console.WriteLine("(Zostaw puste aby pominąć filtr)");

            Console.Write("Kraj wylotu: ");
            string departureCountry = Console.ReadLine();

            Console.Write("Kraj przylotu: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Data wylotu (yyyy-MM-dd): ");
            string dateInput = Console.ReadLine();
            DateTime? departureDate = null;
            if (!string.IsNullOrEmpty(dateInput))
            {
                departureDate = DateTime.Parse(dateInput);
            }

            Console.Write("Maksymalna cena: ");
            string priceInput = Console.ReadLine();
            decimal? maxPrice = null;
            if (!string.IsNullOrEmpty(priceInput))
            {
                maxPrice = decimal.Parse(priceInput);
            }

            List<Flight> results = bookingManager.SearchFlights(
                departureCountry,
                destinationCountry,
                departureDate,
                maxPrice
            );

            if (results.Count == 0)
            {
                Console.WriteLine("\nNie znaleziono lotów.");
                return;
            }

            Console.WriteLine($"\n========== ZNALEZIONO {results.Count} LOTÓW ==========");
            for (int i = 0; i < results.Count; i++)
            {
                Console.WriteLine($"\n--- LOT ID: {results[i].FlightId} ---");
                results[i].DisplayInfo();
            }
        }

        // REZERWACJA MIEJSCA 
        private void MakeReservation()
        {
            Console.WriteLine("\n========== REZERWACJA MIEJSCA ==========");

            List<Flight> flights = flightService.GetAllFlights();

            if (flights.Count == 0)
            {
                Console.WriteLine("Brak dostępnych lotów.");
                return;
            }

            Console.WriteLine("\nDostępne loty:");
            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].AvailableSeats > 0)
                {
                    Console.WriteLine($"\n--- LOT ID: {flights[i].FlightId} ---");
                    flights[i].DisplayInfo();
                }
            }

            Console.Write("\nPodaj ID lotu: ");
            int flightId = int.Parse(Console.ReadLine());
            Flight selectedFlight = flightService.GetFlightById(flightId);
            if (selectedFlight == null)
            {
                Console.WriteLine("Nie znaleziono lotu!");
                return;
            }

            if (selectedFlight.AvailableSeats <= 0)
            {
                Console.WriteLine("Brak wolnych miejsc na tym locie!");
                return;
            }

            // Dane pasażera
            Console.WriteLine("\n--- DANE PASAŻERA ---");
            Passenger passenger = new Passenger();

            Console.Write("Imię: ");
            passenger.FirstName = Console.ReadLine();

            Console.Write("Nazwisko: ");
            passenger.LastName = Console.ReadLine();

            Console.Write("Email: ");
            passenger.Email = Console.ReadLine();

            Console.Write("Telefon: ");
            passenger.Phone = Console.ReadLine();

            Console.Write("Numer paszportu: ");
            passenger.PassportNumber = Console.ReadLine();

            // Dodaj pasażera
            int passengerId = passengerService.AddPassenger(passenger);

            // Utwórz rezerwację
            bookingManager.MakeBooking(passengerId, flightId);

            Console.WriteLine("\n✓ Rezerwacja zakończona pomyślnie!");
        }

        //MOJE REZERWACJE 
        private void ShowMyReservations()
        {
            Console.WriteLine("\n========== MOJE REZERWACJE ==========");
            Console.Write("Podaj swój numer paszportu: ");
            string passportNumber = Console.ReadLine();
            //PO Pasporcie
            List<Passenger> allPassengers = passengerService.GetAllPassengers();
            Passenger foundPassenger = null;

            for (int i = 0; i < allPassengers.Count; i++)
            {
                if (allPassengers[i].PassportNumber == passportNumber)
                {
                    foundPassenger = allPassengers[i];
                    break;
                }
            }

            if (foundPassenger == null)
            {
                Console.WriteLine("Nie znaleziono pasażera o tym numerze paszportu.");
                return;
            }

            bookingManager.ShowPassengerBookings(foundPassenger.PassengerId);
        }

        //ANULOWANIE REZERWACJI
        private void CancelMyReservation()
        {
            Console.WriteLine("\n========== ANULOWANIE REZERWACJI ==========");
            Console.Write("Podaj swój numer paszportu: ");
            string passportNumber = Console.ReadLine();

            // Znajdź pasazera
            List<Passenger> allPassengers = passengerService.GetAllPassengers();
            Passenger foundPassenger = null;

            for (int i = 0; i < allPassengers.Count; i++)
            {
                if (allPassengers[i].PassportNumber == passportNumber)
                {
                    foundPassenger = allPassengers[i];
                    break;
                }
            }

            if (foundPassenger == null)
            {
                Console.WriteLine("Nie znaleziono pasażera o tym numerze paszportu.");
                return;
            }

            // Pokaz rezerwacje tego pasazera
            List<Booking> bookings = bookingService.GetBookingsByPassengerId(foundPassenger.PassengerId);

            if (bookings.Count == 0)
            {
                Console.WriteLine("Nie masz żadnych rezerwacji.");
                return;
            }

            Console.WriteLine("\nTwoje rezerwacje:");
            for (int i = 0; i < bookings.Count; i++)
            {
                Console.WriteLine($"\n--- Rezerwacja #{bookings[i].ReservationId} ---");
                bookings[i].DisplayInfo();
            }

            Console.Write("\nPodaj ID rezerwacji do anulowania: ");
            int reservationId = int.Parse(Console.ReadLine());

            // Sprawdz czy rezerwacja nalezy do tego pasazera
            bool isOwner = false;
            for (int i = 0; i < bookings.Count; i++)
            {
                if (bookings[i].ReservationId == reservationId)
                {
                    isOwner = true;
                    break;
                }
            }

            if (!isOwner)
            {
                Console.WriteLine("Ta rezerwacja nie należy do Ciebie!");
                return;
            }

            Console.Write("Czy na pewno chcesz anulować? (t/n): ");
            string confirm = Console.ReadLine();

            if (confirm.ToLower() == "t")
            {
                bookingManager.CancelBooking(reservationId);
                Console.WriteLine("\n✓ Rezerwacja anulowana!");
            }
        }
    }
}