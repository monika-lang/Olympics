using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Olympiads.EF.Entities
{
    public class City
    {
        public Guid Id { get; set; }

        public Guid CountryId { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }

        public Country? Country { get; set; }

        public List<Olympiad>? Olympiads { get; set; }

        public override string ToString()
        {
            string result = $@"
------------------------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
City: {Name}
Country: {Country.Name}
------------------------------------
";

            return result;
        }
    }
}
