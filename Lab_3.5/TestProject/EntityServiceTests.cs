using BLL;
using BLL.Base;
using BLL.Exceptions;
using BLL.Models;
using DAL.Entities;
using DAL;
using DAL.Interfaces;
// РОЗБЕРИСЬ З ЦИМ СТО ПРОЦ Я ЗАЛИШИВ КОМЕНТИ

namespace TestProject
{
    [TestClass]
    public class EntityServiceTests
    {
        // Ці змінні будуть створюватися заново перед кожним тестом
        private MockDataProvider _mockProvider;
        private EntityContext<BasePerson> _context;
        private EntityService _service;

        // [TestInitialize] - це метод, який запускається
        // АВТОМАТИЧНО перед кожним [TestMethod]
        [TestInitialize]
        public void Setup()
        {
            // Принцип AAA (Arrange):
            // Ми готуємо свіже середовище для кожного тесту
            _mockProvider = new MockDataProvider();
            _context = new EntityContext<BasePerson>(_mockProvider);
            _service = new EntityService(_context);
        }

        [TestMethod]
        public void GetPercentage_CalculatesCorrectly_WhenValidData()
        {
            // Arrange (Підготовка)
            // Готуємо "фальшиві" дані в нашій "базі"
            _mockProvider.People = new List<BasePerson>
            {
                new Student("I", "P", 1, "SK1", "Львів", "A", "1"), // 1 курс, Інше місто
                new Student("O", "I", 1, "SK2", "Київ", "B", "2"),  // 1 курс, Київ
                new Student("A", "S", 1, "SK3", "Одеса", "C", "3"), // 1 курс, Інше місто
                new Student("M", "K", 2, "SK4", "Київ", "D", "4")   // 2 курс (ігнор)
            };
            // Очікуємо: 2 "інших" / 3 (всього 1-курсників) = 66.66...%
            double expectedPercentage = (2.0 / 3.0) * 100.0;

            // Act (Дія)
            // Викликаємо метод, який тестуємо
            double actualPercentage = _service.GetPercentageOfFirstYearsFromOtherCities("fake.path");

            // Assert (Перевірка)
            // Перевіряємо, чи результат відповідає очікуванням
            Assert.AreEqual(expectedPercentage, actualPercentage, 0.001); // 0.001 - похибка для double
        }

        [TestMethod]
        public void GetPercentage_ReturnsZero_WhenNoFirstYears()
        {
            // Arrange
            _mockProvider.People = new List<BasePerson>
            {
                new Student("M", "K", 2, "SK4", "Київ", "D", "4"), // 2 курс
                new Student("S", "B", 3, "SK5", "Львів", "E", "5") // 3 курс
            };

            // Act
            double actualPercentage = _service.GetPercentageOfFirstYearsFromOtherCities("fake.path");

            // Assert
            Assert.AreEqual(0.0, actualPercentage);
        }

        [TestMethod]
        public void GetPercentage_ThrowsException_WhenNoStudents()
        {
            // Arrange
            // Кладемо в базу кого завгодно, але не студентів
            _mockProvider.People = new List<BasePerson>
            {
                new TaxiDriver("Vasyl", "Vodiy", "BC1122")
            };

            // Act & Assert
            // Ми очікуємо, що виклик методу призведе до винятку DataValidationException
            Assert.ThrowsException<DataValidationException>(() =>
            {
                _service.GetPercentageOfFirstYearsFromOtherCities("fake.path");
            });
        }

        [TestMethod]
        public void LoadPeople_ThrowsException_WhenFileIsEmpty()
        {
            // Arrange
            // _mockProvider.People - порожній за замовчуванням

            // Act & Assert
            // Очікуємо кастомний виняток
            var ex = Assert.ThrowsException<DataValidationException>(() =>
            {
                _service.LoadPeople("fake.path");
            });

            // Додатково перевіряємо текст помилки
            Assert.AreEqual("File is empty or corrupted.", ex.Message);
        }

        [TestMethod]
        public void SavePeople_SavesAllData_ToMockProvider()
        {
            // Arrange
            // Готуємо список *Моделей* (BLL), які ми "збережемо"
            var modelsToSave = new List<PersonModel>
            {
                new StudentModel("I", "P", 1, "SK1", "Львів", "A", "1"),
                new TaxiDriverModel("V", "V", "BC1122")
            };

            // Act
            _service.SavePeople("fake.path", modelsToSave);

            // Assert
            // Перевіряємо, чи дані з'явилися в нашій "базі" (MockProvider)
            // і чи вони коректно "змапились" в (DAL) Entities
            var savedData = _mockProvider.People;
            Assert.AreEqual(2, savedData.Count);
            Assert.IsInstanceOfType(savedData[0], typeof(Student));
            Assert.IsInstanceOfType(savedData[1], typeof(TaxiDriver));
            Assert.AreEqual("P", savedData[0].LastName); // Перевірка мапінгу
        }

        [TestMethod]
        // === Тест на "Добре" (Додаткові уміння "Танцювати") ===
        public void GetDanceMoves_ReturnsPolymorphicMoves_Correctly()
        {
            // Arrange
            // Готуємо поліморфний список сутностей (DAL)
            _mockProvider.People = new List<BasePerson>
            {
                new Student("S", "Student", 1, "SK1", "City", "A", "1"),  // Має свій override
                new Acrobat("A", "Acrobat", "Trapeze"),                 // Має свій override
                new TaxiDriver("T", "Taxi", "BC1")                      // Використовує base.Dance()
            };

            // Act
            var danceMoves = _service.GetDanceMoves("fake.path");

            // Assert
            Assert.AreEqual(3, danceMoves.Count);
            Assert.IsTrue(danceMoves[0].Contains("break-dancing")); // Student
            Assert.IsTrue(danceMoves[1].Contains("gracefully"));    // Acrobat
            Assert.IsTrue(danceMoves[2].Contains("awkwardly"));     // TaxiDriver (base)
        }
    }
}