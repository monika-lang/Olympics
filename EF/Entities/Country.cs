using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF.Entities
{
    public class Country
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }

        public List<City>? Cities { get; set; }

        public List<Athlete>? Athletes { get; set; }
        public List<Olympiad>? Olympiads { get; set; }

        public override string ToString()
        {
            string result = $@"
------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
Country: {Name}
------------------
";

            return result;
        }
    }
}
