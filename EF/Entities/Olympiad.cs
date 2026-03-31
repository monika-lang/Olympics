using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF.Entities
{
    public enum OlympiadSeason
    {
        Summer,
        Winter
    }

    public class Olympiad
    {
        public Guid Id { get; set; }

        public Guid CountryId { get; set; }

        public Guid CityId { get; set; }

        public string Name { get; set; }

        public int Year { get; set; }

        public OlympiadSeason Season { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }

        public List<Sport>? Sports { get; set; }

        public List<Athlete>? Athletes { get; set; }

        public Country? Country { get; set; }

        public City? City { get; set; }

        public List<Result>? Results { get; set; }

        public override string ToString()
        {
            string result = $@"
------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
Olympiad name: {Name}
Year the Olympiad was done: {Year}
Season the Olympaid was done in: {Season}
Host Country: {Country.Name}
City Location: {City.Name}
Hosted in: {Season}
Sports: 
";
            if (Sports is not null)
            {
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        result += Sports[i].Name;
                    }
                    catch
                    {
                        break;
                    }
                }
                if (Sports.Count > 3)
                {
                    result += "..";
                }
            }
            else
            {
                result += "None added yet to entry.";
            }
            result += "\nAthletes: ";

            if (Athletes is not null)
            {
                for (int i = 0; i < 3; i++)
                {
                    try
                    {
                        result += Athletes[i].Name;
                    }
                    catch
                    {
                        break;
                    }
                }
                if (Athletes.Count > 3)
                {
                    result += "..";
                }
            }
            else
            {
                result += "None added yet.";
            }
            result += "\n------------------";



            return result;
        }
    }
}
