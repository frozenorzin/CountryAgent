using Country_Agent.Models;

namespace Country_Agent.Data;

public static class CountryData
{
    public static readonly Country[] SampleData =
    {
        new Country
        {
            SerialNumber = 1,
            CountryId = "IN",
            CountryName = "India",
            DescriptionShort = "A country in South Asia.",
            GeneralTemperature = "Varies by region",
            GeneralClimate = "Tropical and subtropical"
        },

        new Country
        {
            SerialNumber = 2,
            CountryId = "JP",
            CountryName = "Japan",
            DescriptionShort = "An island country in East Asia.",
            GeneralTemperature = "Temperate, with regional variation",
            GeneralClimate = "Humid subtropical and temperate"
        },

        new Country
        {
            SerialNumber = 3,
            CountryId = "IS",
            CountryName = "Iceland",
            DescriptionShort = "An island country in the North Atlantic.",
            GeneralTemperature = "Generally cool",
            GeneralClimate = "Subpolar oceanic"
        }
    };
}