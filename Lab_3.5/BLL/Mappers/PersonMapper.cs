using BLL.Base;
using BLL.Models;
using DAL.Interfaces;
using DAL.Entities;
 
namespace BLL.Mappers
{ 
    public static class PersonMapper
    {
        public static PersonModel ToModel(BasePerson entity)
        {
            return entity switch
            {
                Student s => new StudentModel(
                    s.FirstName, 
                    s.LastName, 
                    s.Course, 
                    s.StudentCard,
                    s.CityOfArrival, 
                    s.PassportSeries, 
                    s.PassportNumber),

                TaxiDriver td => new TaxiDriverModel(
                    td.FirstName, 
                    td.LastName, 
                    td.LicenseNumber),

                Acrobat a => new AcrobatModel(
                    a.FirstName, 
                    a.LastName, 
                    a.Specialty),

                _ => throw new InvalidOperationException("Unknown entity type")
            };
        }

        public static BasePerson ToEntity(PersonModel model)
        {
            return model switch
            {
                StudentModel s => new Student(
                    s.FirstName, 
                    s.LastName, 
                    s.Course, 
                    s.StudentCard,
                    s.CityOfArrival, 
                    s.PassportSeries, 
                    s.PassportNumber),

                TaxiDriverModel td => new TaxiDriver(
                    td.FirstName, 
                    td.LastName, 
                    td.LicenseNumber),

                AcrobatModel a => new Acrobat(
                    a.FirstName, 
                    a.LastName, 
                    a.Specialty),

                _ => throw new InvalidOperationException("Unknown model type")
            };
        }
    }
}