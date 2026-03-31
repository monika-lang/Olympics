using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF.Entities
{
    public enum MedalType
    {
        Gold,
        Silver,
        Bronze,
        None
    }

    public class Result
    {
        public Guid Id { get; set; }

        public Guid AthleteId { get; set; }

        public Guid OlympiadId { get; set; }

        public Guid SportId { get; set; }

        public MedalType Medal { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }

        public Athlete? Athlete { get; set; }

        public Olympiad? Olympiad { get; set; }

        public Sport? Sport { get; set; }

        public override string ToString()
        {
            string result = $@"
------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
Medal: {Medal}
Given to: {Athlete.Name}
Olympiad: {Olympiad.Name}
Sport: {Sport.Name}
------------------
";

            return result;
        }
    }
}
