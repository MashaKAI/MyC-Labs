using BLL.Base;

namespace BLL.Models
{
    public class TaxiDriverModel : PersonModel
    {
        public string LicenseNumber { get; set; }

        public TaxiDriverModel() { }

        public TaxiDriverModel(string firstName, string lastName, string licenseNumber)
            : base(firstName, lastName)
        {
            LicenseNumber = licenseNumber;
        }
    }
}