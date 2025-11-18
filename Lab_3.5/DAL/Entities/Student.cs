using DAL.Interfaces;
using System;

namespace DAL.Entities
{
    [Serializable]
    public class Student : BasePerson
    {
        public int Course { get; set; }
        public string StudentCard { get; set; }
        public string CityOfArrival { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }

        public Student() { }

        public Student(string firstName, string lastName, int course, string studentCard,
                       string cityOfArrival, string passportSeries, string passportNumber)
            : base(firstName, lastName)
        {
            Course = course;
            StudentCard = studentCard;
            CityOfArrival = cityOfArrival;
            PassportSeries = passportSeries;
            PassportNumber = passportNumber;
        }

        public override string GetInfo()
        {
            return $"{FirstName} {LastName}, {Course} course, from {CityOfArrival}";
        }

        public override string Dance()
        {
            return $"{FirstName} {LastName} is break-dancing!";
        }
    }
}