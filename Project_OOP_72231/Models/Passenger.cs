using System;

namespace SystemRezerwacjiMiejsc
{
    public class Passenger
    {
        public int PassengerId;
        public string FirstName;
        public string LastName;
        public string Email;
        public string Phone;
        public string PassportNumber;

        public Passenger()
        {
        }

        public string GetFullName()
        {
            return FirstName + " " + LastName;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {PassengerId}");
            Console.WriteLine($"Imię i nazwisko: {GetFullName()}");
            Console.WriteLine($"Nr paszportu: {PassportNumber}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Telefon: {Phone}");
        }
    }
}