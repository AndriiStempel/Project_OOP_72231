using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class DepartureDateFilter
    {
        public static List<Flight> FilterByDate(List<Flight> flights, DateTime date)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DepartureDate.Date == date.Date)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByDateRange(List<Flight> flights, DateTime startDate, DateTime endDate)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DepartureDate >= startDate && flights[i].DepartureDate <= endDate)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByMonth(List<Flight> flights, int year, int month)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DepartureDate.Year == year && flights[i].DepartureDate.Month == month)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }
    }
}
