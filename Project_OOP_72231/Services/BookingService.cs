using Microsoft.Data.SqlClient;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class BookingService
    {
        private FlightService flightService;
        private PassengerService passengerService;

        public BookingService()
        {
            flightService = new FlightService();
            passengerService = new PassengerService();
        }

        public int CreateBooking(Booking booking)
        {
            Flight flight = flightService.GetFlightById(booking.FlightId);
            if (flight == null)
            {
                Console.WriteLine("Nie znaleziono lotu!");
                return -1;
            }

            if (flight.AvailableSeats <= 0)
            {
                Console.WriteLine("Brak wolnych miejsc!");
                return -1;
            }

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Reservations (PassengerId, FlightId, ReservationDate, SeatNumber, Status)
                                   OUTPUT INSERTED.ReservationId
                                   VALUES (@PassengerId, @FlightId, @ReservationDate, @SeatNumber, @Status)";

                cmd.Parameters.AddWithValue("@PassengerId", booking.PassengerId);
                cmd.Parameters.AddWithValue("@FlightId", booking.FlightId);
                cmd.Parameters.AddWithValue("@ReservationDate", booking.ReservationDate);
                cmd.Parameters.AddWithValue("@SeatNumber", booking.SeatNumber);
                cmd.Parameters.AddWithValue("@Status", booking.Status);
                int reservationId = (int)cmd.ExecuteScalar();
                flightService.UpdateSeats(booking.FlightId, flight.AvailableSeats - 1);

                Console.WriteLine($"Rezerwacja utworzona! ID: {reservationId}");
                return reservationId;
            }
        }

        public List<Booking> GetAllBookings()
        {
            List<Booking> bookings = new List<Booking>();

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Reservations ORDER BY ReservationDate DESC";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Booking booking = new Booking();
                        booking.ReservationId = reader.GetInt32(0);
                        booking.PassengerId = reader.GetInt32(1);
                        booking.FlightId = reader.GetInt32(2);
                        booking.ReservationDate = reader.GetDateTime(3);
                        booking.SeatNumber = reader.GetString(4);
                        booking.Status = reader.GetString(5);

                        bookings.Add(booking);
                    }
                }
            }

            foreach (var booking in bookings)
            {
                booking.Passenger = passengerService.GetPassengerById(booking.PassengerId);
                booking.Flight = flightService.GetFlightById(booking.FlightId);
            }

            return bookings;
        }

        public Booking GetBookingById(int reservationId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Reservations WHERE ReservationId = @ReservationId";
                cmd.Parameters.AddWithValue("@ReservationId", reservationId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Booking booking = new Booking();
                        booking.ReservationId = reader.GetInt32(0);
                        booking.PassengerId = reader.GetInt32(1);
                        booking.FlightId = reader.GetInt32(2);
                        booking.ReservationDate = reader.GetDateTime(3);
                        booking.SeatNumber = reader.GetString(4);
                        booking.Status = reader.GetString(5);

                        booking.Passenger = passengerService.GetPassengerById(booking.PassengerId);
                        booking.Flight = flightService.GetFlightById(booking.FlightId);

                        return booking;
                    }
                }
            }

            return null;
        }
        public List<Booking> GetBookingsByPassengerId(int passengerId)
        {
            List<Booking> bookings = new List<Booking>();

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Reservations WHERE PassengerId = @PassengerId ORDER BY ReservationDate DESC";
                cmd.Parameters.AddWithValue("@PassengerId", passengerId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Booking booking = new Booking();
                        booking.ReservationId = reader.GetInt32(0);
                        booking.PassengerId = reader.GetInt32(1);
                        booking.FlightId = reader.GetInt32(2);
                        booking.ReservationDate = reader.GetDateTime(3);
                        booking.SeatNumber = reader.GetString(4);
                        booking.Status = reader.GetString(5);

                        bookings.Add(booking);
                    }
                }
            }

            foreach (var booking in bookings)
            {
                booking.Passenger = passengerService.GetPassengerById(booking.PassengerId);
                booking.Flight = flightService.GetFlightById(booking.FlightId);
            }

            return bookings;
        }
        public void UpdateBooking(Booking booking)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Reservations SET 
                                   SeatNumber = @SeatNumber,
                                   Status = @Status
                                   WHERE ReservationId = @ReservationId";

                cmd.Parameters.AddWithValue("@ReservationId", booking.ReservationId);
                cmd.Parameters.AddWithValue("@SeatNumber", booking.SeatNumber);
                cmd.Parameters.AddWithValue("@Status", booking.Status);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Rezerwacja została zaktualizowana!");
            }
        }
        public void DeleteBooking(int reservationId)
        {
            Booking booking = GetBookingById(reservationId);
            if (booking == null)
            {
                Console.WriteLine("Nie znaleziono rezerwacji!");
                return;
            }

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Reservations WHERE ReservationId = @ReservationId";
                cmd.Parameters.AddWithValue("@ReservationId", reservationId);
                cmd.ExecuteNonQuery();
                Flight flight = flightService.GetFlightById(booking.FlightId);
                flightService.UpdateSeats(booking.FlightId, flight.AvailableSeats + 1);

                Console.WriteLine("Rezerwacja została anulowana!");
            }
        }
    }
}
