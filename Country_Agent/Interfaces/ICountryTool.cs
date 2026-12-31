using Country_Agent.Models;

namespace Country_Agent.Interfaces
{
    public interface ICountryTool
    {
        Task <List<Country>> GetCountriesAsync();
    }
}

// we can add similar way, Flight search interface with methods like GetFlightsAsync, GetFlightDetailsAsync etc.
// and also SearchTravelInfo interface with methods like GetTravelInfoAsync, GetTravelTipsAsync etc.