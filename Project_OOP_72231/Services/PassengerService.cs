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
    public class PassengerService
    {
        public int AddPassenger(Passenger passenger)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Passengers (FirstName, LastName, Email, Phone, PassportNumber)
                                   OUTPUT INSERTED.PassengerId
                                   VALUES (@FirstName, @LastName, @Email, @Phone, @PassportNumber)";

                cmd.Parameters.AddWithValue("@FirstName", passenger.FirstName);
                cmd.Parameters.AddWithValue("@LastName", passenger.LastName);
                cmd.Parameters.AddWithValue("@Email", passenger.Email);
                cmd.Parameters.AddWithValue("@Phone", passenger.Phone);
                cmd.Parameters.AddWithValue("@PassportNumber", passenger.PassportNumber);

                int passengerId = (int)cmd.ExecuteScalar();
                Console.WriteLine($"Pasażer został dodany! ID: {passengerId}");
                return passengerId;
            }
        }

        public List<Passenger> GetAllPassengers()
        {
            List<Passenger> passengers = new List<Passenger>();

            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Passengers ORDER BY LastName, FirstName";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Passenger passenger = new Passenger();
                        passenger.PassengerId = reader.GetInt32(0);
                        passenger.FirstName = reader.GetString(1);
                        passenger.LastName = reader.GetString(2);
                        passenger.Email = reader.GetString(3);
                        passenger.Phone = reader.GetString(4);
                        passenger.PassportNumber = reader.GetString(5);

                        passengers.Add(passenger);
                    }
                }
            }

            return passengers;
        }

        public Passenger GetPassengerById(int passengerId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Passengers WHERE PassengerId = @PassengerId";
                cmd.Parameters.AddWithValue("@PassengerId", passengerId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Passenger passenger = new Passenger();
                        passenger.PassengerId = reader.GetInt32(0);
                        passenger.FirstName = reader.GetString(1);
                        passenger.LastName = reader.GetString(2);
                        passenger.Email = reader.GetString(3);
                        passenger.Phone = reader.GetString(4);
                        passenger.PassportNumber = reader.GetString(5);

                        return passenger;
                    }
                }
            }

            return null;
        }

        public void UpdatePassenger(Passenger passenger)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Passengers SET 
                                   FirstName = @FirstName,
                                   LastName = @LastName,
                                   Email = @Email,
                                   Phone = @Phone,
                                   PassportNumber = @PassportNumber
                                   WHERE PassengerId = @PassengerId";

                cmd.Parameters.AddWithValue("@PassengerId", passenger.PassengerId);
                cmd.Parameters.AddWithValue("@FirstName", passenger.FirstName);
                cmd.Parameters.AddWithValue("@LastName", passenger.LastName);
                cmd.Parameters.AddWithValue("@Email", passenger.Email);
                cmd.Parameters.AddWithValue("@Phone", passenger.Phone);
                cmd.Parameters.AddWithValue("@PassportNumber", passenger.PassportNumber);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Pasażer został zaktualizowany!");
            }
        }

        public void DeletePassenger(int passengerId)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Reservations WHERE PassengerId = @PassengerId";
                cmd.Parameters.AddWithValue("@PassengerId", passengerId);
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    Console.WriteLine("Nie można usunąć pasażera - ma rezerwacje!");
                    return;
                }

                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM Passengers WHERE PassengerId = @PassengerId";
                cmd.Parameters.AddWithValue("@PassengerId", passengerId);
                cmd.ExecuteNonQuery();

                Console.WriteLine("Pasażer został usunięty!");
            }
        }
    }
}
