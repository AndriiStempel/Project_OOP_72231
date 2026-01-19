using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemRezerwacjiMiejsc
{
    public class AirportFilter
    {
        public static List<Flight> FilterByDepartureAirport(List<Flight> flights, string airportCode)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DepartureAirport.ToLower() == airportCode.ToLower())
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByDestinationAirport(List<Flight> flights, string airportCode)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                if (flights[i].DestinationAirport.ToLower() == airportCode.ToLower())
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }

        public static List<Flight> FilterByRoute(List<Flight> flights, string departureAirport, string destinationAirport)
        {
            List<Flight> result = new List<Flight>();

            for (int i = 0; i < flights.Count; i++)
            {
                bool matchDeparture = flights[i].DepartureAirport.ToLower() == departureAirport.ToLower();
                bool matchDestination = flights[i].DestinationAirport.ToLower() == destinationAirport.ToLower();

                if (matchDeparture && matchDestination)
                {
                    result.Add(flights[i]);
                }
            }

            return result;
        }
    }
}
