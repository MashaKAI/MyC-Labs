using BLL;
using BLL.Base;
using BLL.Exceptions;
using BLL.Models;
using System.Text;

namespace PL
{
    public static class Menu
    {
        public static void MainMenu()
        {
            Console.OutputEncoding = Encoding.UTF8; // for ukr mazafaka

            try
            {
                Console.WriteLine("-----| МЕНЮ |-----");
                Console.WriteLine("Оберіть тип серіалізації:");
                Console.WriteLine("  1: JSON");
                Console.WriteLine("  2: Binary (Легка)");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                Console.Write("Введіть ім'я файлу (без розширення): ");
                string fileName = Console.ReadLine();

                string filePath = $"{fileName}.{GetExtension(choice)}";

                var service = ProviderFactory.CreateService(choice);
                List<PersonModel> people;

                if (File.Exists(filePath))
                {
                    Console.WriteLine("Файл знайдено, десеріалізація...");
                    people = service.LoadPeople(filePath);
                }
                else
                {
                    Console.WriteLine("Файл не знайдено, створення даних за замовчуванням...");
                    people = CreateDefaultPeople();
                    service.SavePeople(filePath, people);
                    Console.WriteLine($"Дані збережено у {filePath}");
                }

                Console.WriteLine("\n--- Усі сутності у файлі ---");
                foreach (var p in people)
                {
                    Console.WriteLine($"[{p.GetType().Name}] {p.FirstName} {p.LastName}");
                }

                Console.WriteLine("\n--- Демонстрація вміння 'Танцювати' ---");
                var danceMoves = service.GetDanceMoves(filePath);
                danceMoves.ForEach(Console.WriteLine);

                Console.WriteLine("\n--- Статистика по студентам ---");
                double percentage = service.GetPercentageOfFirstYearsFromOtherCities(filePath);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Відсоток студентів 1-го курсу з інших міст: {percentage:F2}%");
                Console.ResetColor();
            }
            // твій кастомний ексепшн МАША НАДА ЗНАТЬ ЦЕ!!!
            catch (DataValidationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nПОМИЛКА: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nКРИТИЧНА ПОМИЛКА: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static string GetExtension(string choice)
        {
            return choice switch
            {
                "1" => "json",
                "2" => "bin",
                _ => "json" // За замовчуванням
            };
        }

        private static List<PersonModel> CreateDefaultPeople()
        {
            return new List<PersonModel>
            {
                new StudentModel("Іван", "Петренко", 1, "SK101", "Київ", "ME", "123456"),
                new StudentModel("Ольга", "Іваненко", 1, "SK102", "Львів", "ME", "234567"),
                new StudentModel("Андрій", "Сидоренко", 1, "SK103", "Харків", "MT", "345678"),
                new StudentModel("Марія", "Коваленко", 2, "SK104", "Київ", "KE", "456789"),
                new StudentModel("Семен", "Бондаренко", 1, "SK105", "Київ", "AT", "567890"),

                new TaxiDriverModel("Василь", "Водій", "BC1122"),
                new AcrobatModel("Олена", "Гнучка", "Trapeze")
            };
        }
    }
}