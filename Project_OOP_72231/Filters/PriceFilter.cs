using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace SystemRezerwacjiMiejsc
{
    public class PriceFilter
    {
        public static List<Flight> FilterByMaxPrice(List<Flight> flights, decimal maxPrice)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].Price <= maxPrice)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByMinPrice(List<Flight> flights, decimal minPrice)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].Price >= minPrice)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByPriceRange(List<Flight> flights, decimal minPrice, decimal maxPrice)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].Price >= minPrice && flights[i].Price <= maxPrice)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }
    }
}