using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class DepartureCountryFilter
    {
        public static List<Flight> Filter(List<Flight> flights, string country)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DepartureCountry.ToLower().Contains(country.ToLower()))
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }
    }
}
