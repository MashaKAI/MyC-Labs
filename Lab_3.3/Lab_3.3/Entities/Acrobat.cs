using DAL.Interfaces;
using System;

namespace DAL.Entities
{
    [Serializable]
    public class Acrobat : BasePerson
    {
        public string Specialty { get; set; }  

        public Acrobat() { }

        public Acrobat(string firstName, string lastName, string specialty)
            : base(firstName, lastName)
        {
            Specialty = specialty;
        }

        public override string GetInfo()
        {
            return $"Acrobat: {FirstName} {LastName}, Specialty: {Specialty}";
        }

        public override string Dance()
        {
            return $"{FirstName} {LastName} is dancing gracefully.";
        }
    }
}