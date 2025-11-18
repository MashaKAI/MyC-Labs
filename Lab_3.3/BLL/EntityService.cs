using BLL.Base;
using BLL.Exceptions; 
using BLL.Mappers;
using BLL.Models;
using DAL;
using DAL.Interfaces;

namespace BLL
{
    public class EntityService
    {
        private readonly EntityContext<BasePerson> _context;

        public EntityService(EntityContext<BasePerson> context)
        {
            _context = context;
        }

        public void SavePeople(string filePath, List<PersonModel> people) //перевірка вхідних даних і перетворення через мапер
        {
            if (people == null) throw new ArgumentNullException(nameof(people));

            var entities = people.Select(PersonMapper.ToEntity).ToList();
            _context.Save(filePath, entities);
        }

        public List<PersonModel> LoadPeople(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new DataValidationException($"File not found: {filePath}");
            }

            var entities = _context.Load(filePath);
            if (entities == null || !entities.Any())
            {
                throw new DataValidationException("File is empty or corrupted.");
            }

            return entities.Select(PersonMapper.ToModel).ToList();
        }

        public double GetPercentageOfFirstYearsFromOtherCities(string filePath)
        {
            var allPeople = LoadPeople(filePath);
            var allStudents = allPeople.OfType<StudentModel>().ToList();

            if (!allStudents.Any())
            {
                throw new DataValidationException("No students found in the file to calculate statistics.");
            }
           
            var firstYearStudents = allStudents.Where(s => s.Course == 1).ToList();

            if (!firstYearStudents.Any())
            {
                
                return 0.0;
            }
         
            string homeCity = "Kuiv";
     
            var fromOtherCities = firstYearStudents
                .Count(s => !s.CityOfArrival.Equals(homeCity, StringComparison.OrdinalIgnoreCase));


            return (double)fromOtherCities / firstYearStudents.Count * 100.0;
        }

        public List<string> GetDanceMoves(string filePath)
        {
            var peopleEntities = _context.Load(filePath);
            return peopleEntities.Select(p => p.Dance()).ToList();
        }
    }
}