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
    public class FlightService
    {
        public void AddFlight(Flight flight)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Flights (FlightNumber, DepartureCountry, DestinationCountry, 
                                   DepartureAirport, DestinationAirport, DepartureDate, ArrivalDate, 
                                   Price, AvailableSeats, FlightClass)
                                   VALUES (@FlightNumber, @DepartureCountry, @DestinationCountry, 
                                   @DepartureAirport, @DestinationAirport, @DepartureDate, @ArrivalDate, 
                                   @Price, @AvailableSeats, @FlightClass)";

                cmd.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                cmd.Parameters.AddWithValue("@DepartureCountry", flight.DepartureCountry);
                cmd.Parameters.AddWithValue("@DestinationCountry", flight.DestinationCountry);
                cmd.Parameters.AddWithValue("@DepartureAirport", flight.DepartureAirport);
                cmd.Parameters.AddWithValue("@DestinationAirport", flight.DestinationAirport);
                cmd.Parameters.AddWithValue("@DepartureDate", flight.DepartureDate);
                cmd.Parameters.AddWithValue("@ArrivalDate", flight.ArrivalDate);
                cmd.Parameters.AddWithValue("@Price", flight.Price);
                cmd.Parameters.AddWithValue("@AvailableSeats", flight.AvailableSeats);
                cmd.Parameters.AddWithValue("@FlightClass", flight.FlightClass);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Lot został dodany!");
            }
        }

        public List<Flight> GetAllFlights()
        {
            List<Flight> flights = new List<Flight>();

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Flights ORDER BY DepartureDate";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Flight flight = new Flight();
                        flight.FlightId = reader.GetInt32(0);
                        flight.FlightNumber = reader.GetString(1);
                        flight.DepartureCountry = reader.GetString(2);
                        flight.DestinationCountry = reader.GetString(3);
                        flight.DepartureAirport = reader.GetString(4);
                        flight.DestinationAirport = reader.GetString(5);
                        flight.DepartureDate = reader.GetDateTime(6);
                        flight.ArrivalDate = reader.GetDateTime(7);
                        flight.Price = reader.GetDecimal(8);
                        flight.AvailableSeats = reader.GetInt32(9);
                        flight.FlightClass = reader.GetString(10);

                        flights.Add(flight);
                    }
                }
            }

            return flights;
        }
        public Flight GetFlightById(int flightId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Flights WHERE FlightId = @FlightId";
                cmd.Parameters.AddWithValue("@FlightId", flightId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Flight flight = new Flight();
                        flight.FlightId = reader.GetInt32(0);
                        flight.FlightNumber = reader.GetString(1);
                        flight.DepartureCountry = reader.GetString(2);
                        flight.DestinationCountry = reader.GetString(3);
                        flight.DepartureAirport = reader.GetString(4);
                        flight.DestinationAirport = reader.GetString(5);
                        flight.DepartureDate = reader.GetDateTime(6);
                        flight.ArrivalDate = reader.GetDateTime(7);
                        flight.Price = reader.GetDecimal(8);
                        flight.AvailableSeats = reader.GetInt32(9);
                        flight.FlightClass = reader.GetString(10);

                        return flight;
                    }
                }
            }

            return null;
        }

        public void UpdateFlight(Flight flight)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Flights SET 
                                   FlightNumber = @FlightNumber,
                                   DepartureCountry = @DepartureCountry,
                                   DestinationCountry = @DestinationCountry,
                                   DepartureAirport = @DepartureAirport,
                                   DestinationAirport = @DestinationAirport,
                                   DepartureDate = @DepartureDate,
                                   ArrivalDate = @ArrivalDate,
                                   Price = @Price,
                                   AvailableSeats = @AvailableSeats,
                                   FlightClass = @FlightClass
                                   WHERE FlightId = @FlightId";

                cmd.Parameters.AddWithValue("@FlightId", flight.FlightId);
                cmd.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                cmd.Parameters.AddWithValue("@DepartureCountry", flight.DepartureCountry);
                cmd.Parameters.AddWithValue("@DestinationCountry", flight.DestinationCountry);
                cmd.Parameters.AddWithValue("@DepartureAirport", flight.DepartureAirport);
                cmd.Parameters.AddWithValue("@DestinationAirport", flight.DestinationAirport);
                cmd.Parameters.AddWithValue("@DepartureDate", flight.DepartureDate);
                cmd.Parameters.AddWithValue("@ArrivalDate", flight.ArrivalDate);
                cmd.Parameters.AddWithValue("@Price", flight.Price);
                cmd.Parameters.AddWithValue("@AvailableSeats", flight.AvailableSeats);
                cmd.Parameters.AddWithValue("@FlightClass", flight.FlightClass);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Lot został zaktualizowany!");
            }
        }

        public void DeleteFlight(int flightId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Reservations WHERE FlightId = @FlightId";
                cmd.Parameters.AddWithValue("@FlightId", flightId);
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    Console.WriteLine("Nie można usunąć lotu - są rezerwacje!");
                    return;
                }

                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM Flights WHERE FlightId = @FlightId";
                cmd.Parameters.AddWithValue("@FlightId", flightId);
                cmd.ExecuteNonQuery();

                Console.WriteLine("Lot został usunięty!");
            }
        }
        public void UpdateSeats(int flightId, int newSeatsCount)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Flights SET AvailableSeats = @Seats WHERE FlightId = @FlightId";
                cmd.Parameters.AddWithValue("@FlightId", flightId);
                cmd.Parameters.AddWithValue("@Seats", newSeatsCount);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
