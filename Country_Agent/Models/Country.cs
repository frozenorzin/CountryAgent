namespace Country_Agent.Models;
public class Country
{
    public int SerialNumber { get; set; }

    public string CountryId { get; set; } = "";

    public string CountryName { get; set; } = "";

    public string DescriptionShort { get; set; } = "";

    public string GeneralTemperature { get; set; } = "";

    public string GeneralClimate { get; set; } = "";
}
