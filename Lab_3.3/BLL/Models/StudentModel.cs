using BLL.Base;

namespace BLL.Models
{
    public class StudentModel : PersonModel
    {
        public int Course { get; set; }
        public string StudentCard { get; set; }
        public string CityOfArrival { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }

        public StudentModel() { }

        public StudentModel(string firstName, string lastName, int course, string studentCard,
                            string cityOfArrival, string passportSeries, string passportNumber)
            : base(firstName, lastName)
        {
            Course = course;
            StudentCard = studentCard;
            CityOfArrival = cityOfArrival;
            PassportSeries = passportSeries;
            PassportNumber = passportNumber;
        }
    }
}