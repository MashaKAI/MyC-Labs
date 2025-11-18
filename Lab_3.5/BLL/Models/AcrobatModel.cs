using BLL.Base;

namespace BLL.Models
{
    public class AcrobatModel : PersonModel
    {
        public string Specialty { get; set; }

        public AcrobatModel() { }

        public AcrobatModel(string firstName, string lastName, string specialty)
            : base(firstName, lastName)
        {
            Specialty = specialty;
        }
    }
}