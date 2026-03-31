using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF.Entities
{
    public class Athlete
    {
        public Guid Id { get; set; }

        public Guid SportId { get; set; }

        public Guid CountryId { get; set; }

        public Guid OlympiadId { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string Family_Name { get; set; }

        public string Image {  get; set; }

        public DateTime DateOfBirth { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }

        public Sport? Sport { get; set; }

        public Country? Country { get; set; }

        public Olympiad? Olympiad { get; set; }

        public List<Result>? Results { get; set; }

        public override string ToString()
        {
            string result = $@"
{Image}
------------------------------------
Entry Added at: {CreatedAt.Year}/{CreatedAt.Month}/{CreatedAt.Day}
Full Name: {Name} {Surname} {Family_Name}
Sport: {Sport.Name}
Medals: 
";
            if (Results is not null || Results.Count != 0)
            {
                try
                {
                    for (int i = 0; i < 3; i++)
                    {
                        result += Results[i].Medal;
                        result += ", ";
                    }
                    result += "..\n";
                }
                catch
                {
                    result += '\n';
                }
            }
            else
            {
                result += "[NONE ADDED TO ATHLETE ENTRY]";
            }
            result += "------------------------------------";
            return result;
        }
    }
}
