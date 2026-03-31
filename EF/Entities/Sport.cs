using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF.Entities
{
    public class Sport
    {
        public Guid Id { get; set; }

        public Guid OlympiadId { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }

        public Olympiad? Olympiad { get; set; }

        public List<Athlete>? Athletes { get; set; }

        public List<Result>? Results { get; set; }

        public override string ToString()
        {
            string result = $@"
------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
Name: {Name}
Associated Olympiad: {Olympiad.Name}
Ammount of Athletes participating in sport: {Athletes.Count}
------------------
";

            return result;
        }
    }
}
