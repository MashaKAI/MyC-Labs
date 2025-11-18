using BLL.Base;
using BLL.Exceptions; 
using BLL.Mappers;
using BLL.Models;
using DAL;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
// машка запомни шо в тебе тут кастомний виняток і ти чотка тіпа

namespace BLL
{

    public class EntityService
    {
        private readonly EntityContext<BasePerson> _context;

        public EntityService(EntityContext<BasePerson> context)
        {
            _context = context;
        }

        public void SavePeople(string filePath, List<PersonModel> people)
        {
            if (people == null) throw new ArgumentNullException(nameof(people));

            var entities = people.Select(PersonMapper.ToEntity).ToList();
            _context.Save(filePath, entities);
        }

        public List<PersonModel> LoadPeople(string filePath)
        {
            var entities = _context.Load(filePath);
            if (entities == null || !entities.Any())
            {
                // Ця перевірка тут доречна
                throw new DataValidationException("File is empty or corrupted.");
            }

            return entities.Select(PersonMapper.ToModel).ToList();
        }

        // за твоїм варіантом завдання 
        public double GetPercentageOfFirstYearsFromOtherCities(string filePath)
        {
            var allPeople = LoadPeople(filePath); // Тепер цей виклик можна тестувати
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

            string homeCity = "Kiev";

            // Для немєсних не з киева
            var fromOtherCities = firstYearStudents
                .Count(s => !s.CityOfArrival.Equals(homeCity, StringComparison.OrdinalIgnoreCase));

            // Рахуємо відсоток
            return (double)fromOtherCities / firstYearStudents.Count * 100.0;
        }

        public List<string> GetDanceMoves(string filePath)
        {
            var peopleEntities = _context.Load(filePath);
            return peopleEntities.Select(p => p.Dance()).ToList();
        }
    }
    //public class EntityService
    //{
    //    private readonly EntityContext<BasePerson> _context;

    //    public EntityService(EntityContext<BasePerson> context)
    //    {
    //        _context = context;
    //    }

    //    public void SavePeople(string filePath, List<PersonModel> people)
    //    {
    //        if (people == null) throw new ArgumentNullException(nameof(people));

    //        var entities = people.Select(PersonMapper.ToEntity).ToList();
    //        _context.Save(filePath, entities);
    //    }

    //    public List<PersonModel> LoadPeople(string filePath)
    //    {
    //        if (!File.Exists(filePath))
    //        {
    //            throw new DataValidationException($"File not found: {filePath}");
    //        }

    //        var entities = _context.Load(filePath);
    //        if (entities == null || !entities.Any())
    //        {
    //            throw new DataValidationException("File is empty or corrupted.");
    //        }

    //        return entities.Select(PersonMapper.ToModel).ToList();
    //    }

    //    // за твоїм варіантом завдання 
    //    public double GetPercentageOfFirstYearsFromOtherCities(string filePath)
    //    {
    //        var allPeople = LoadPeople(filePath);
    //        var allStudents = allPeople.OfType<StudentModel>().ToList();

    //        if (!allStudents.Any())
    //        {
    //            throw new DataValidationException("No students found in the file to calculate statistics.");
    //        }

    //        var firstYearStudents = allStudents.Where(s => s.Course == 1).ToList();

    //        if (!firstYearStudents.Any())
    //        {

    //            return 0.0;
    //        }

    //        string homeCity = "Kuiv";
    //        // Для немєсних не з киева
    //        var fromOtherCities = firstYearStudents
    //            .Count(s => !s.CityOfArrival.Equals(homeCity, StringComparison.OrdinalIgnoreCase));

    //        // Рахуємо відсоток
    //        return (double)fromOtherCities / firstYearStudents.Count * 100.0;
    //    }

    //    public List<string> GetDanceMoves(string filePath)
    //    {
    //        var peopleEntities = _context.Load(filePath);
    //        return peopleEntities.Select(p => p.Dance()).ToList();
    //    }
    //}
}