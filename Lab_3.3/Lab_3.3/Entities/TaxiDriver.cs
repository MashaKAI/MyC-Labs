using DAL.Interfaces;

namespace DAL.Entities
{
    [Serializable]
    public class TaxiDriver : BasePerson
    {
        public string LicenseNumber { get; set; }

        public TaxiDriver() { }

        public TaxiDriver(string firstName, string lastName, string licenseNumber)
            : base(firstName, lastName)
        {
            LicenseNumber = licenseNumber;
        }

        public override string GetInfo()
        {
            return $"Taxi Driver: {FirstName} {LastName}, License: {LicenseNumber}";
        }
    }
}