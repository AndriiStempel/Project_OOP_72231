using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;


namespace SystemRezerwacjiMiejsc
{
    public static class Database
    {
    private const string DB_NAME = @"Data Source=localhost\SQLEXPRESS;
        Initial Catalog=SystemRezerwacjiMiejsc;
        Integrated Security=True;
        Encrypt=False;
        TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(DB_NAME);
            conn.Open();
            return conn;
        }

        public static void Initialize()
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Flights')
                CREATE TABLE Flights
                (
                    FlightId INT PRIMARY KEY IDENTITY(1,1),
                    FlightNumber NVARCHAR(10),
                    DepartureCountry NVARCHAR(100),
                    DestinationCountry NVARCHAR(100),
                    DepartureAirport NVARCHAR(100),
                    DestinationAirport NVARCHAR(100),
                    DepartureDate DATETIME,
                    ArrivalDate DATETIME,
                    Price DECIMAL(10,2),
                    AvailableSeats INT,
                    FlightClass NVARCHAR(20)
                );

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Passengers')
                CREATE TABLE Passengers     
                (
                    PassengerId INT PRIMARY KEY IDENTITY(1,1),
                    FirstName NVARCHAR(50),
                    LastName NVARCHAR(50),
                    Email NVARCHAR(100),
                    Phone NVARCHAR(20),
                    PassportNumber NVARCHAR(20)
                );

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reservations')
                CREATE TABLE Reservations   
                (
                    ReservationId INT PRIMARY KEY IDENTITY(1,1),
                    PassengerId INT,
                    FlightId INT,
                    ReservationDate DATETIME,
                    SeatNumber NVARCHAR(10),
                    Status NVARCHAR(20),
                    FOREIGN KEY (PassengerId) REFERENCES Passengers(PassengerId),
                    FOREIGN KEY (FlightId) REFERENCES Flights(FlightId)
                );
                ";
                cmd.ExecuteNonQuery();
            }

            Seed();
        }

        private static void Seed()
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Flights";
                int count = (int)cmd.ExecuteScalar();

                if (count > 0) return;

                cmd.CommandText = @"
                INSERT INTO Flights (FlightNumber, DepartureCountry, DestinationCountry, DepartureAirport, DestinationAirport, DepartureDate, ArrivalDate, Price, AvailableSeats, FlightClass) VALUES
                ('LO123', 'Polska', 'Francja', 'WAW', 'CDG', '2026-02-15 08:00', '2026-02-15 10:30', 450.00, 150, 'Economy'),
                ('LO456', 'Polska', 'Niemcy', 'WAW', 'FRA', '2026-02-20 14:00', '2026-02-20 15:45', 320.00, 180, 'Economy'),
                ('LO789', 'Polska', 'Włochy', 'KRK', 'FCO', '2026-03-01 10:00', '2026-03-01 12:30', 550.00, 120, 'Business'),
                ('BA001', 'Wielka Brytania', 'USA', 'LHR', 'JFK', '2026-02-25 18:00', '2026-02-25 21:00', 1200.00, 200, 'Business'),
                ('AF202', 'Francja', 'Hiszpania', 'CDG', 'MAD', '2026-03-10 09:00', '2026-03-10 11:00', 280.00, 160, 'Economy'),
                ('LH303', 'Niemcy', 'Włochy', 'FRA', 'FCO', '2026-03-15 12:00', '2026-03-15 13:45', 390.00, 140, 'Economy'),
                ('W6404', 'Polska', 'Hiszpania', 'KRK', 'BCN', '2026-03-20 07:30', '2026-03-20 10:15', 340.00, 180, 'Economy'),
                ('FR505', 'Polska', 'Irlandia', 'WAW', 'DUB', '2026-03-25 16:00', '2026-03-25 18:30', 250.00, 189, 'Economy');

                INSERT INTO Passengers (FirstName, LastName, Email, Phone, PassportNumber) VALUES
                ('Jan', 'Kowalski', 'jan.kowalski@email.com', '+48123456789', 'AB1234567'),
                ('Anna', 'Nowak', 'anna.nowak@email.com', '+48987654321', 'CD7654321'),
                ('Piotr', 'Wiśniewski', 'piotr.wisniewski@email.com', '+48555666777', 'EF9876543');
                ";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
