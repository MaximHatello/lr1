using System;
using System.Collections.Generic;
using System.Linq;
using Entities;
using FileOperations;
using FileOperations.Interfaces;
using ConsoleApp.Services;
using Entities.Interfaces;

namespace ConsoleApp
{
    public class ConsoleMenu
    {
        private readonly IEntityRepository<AbstractPerson> _repository;
        private readonly StudentService _studentService;
        private readonly string _filePath;

        public ConsoleMenu(IEntityRepository<AbstractPerson> repository, string filePath)
        {
            _repository = repository;
            _studentService = new StudentService();
            _filePath = filePath;
        }

        public void ShowMainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== University Management System ===");
                Console.WriteLine("1. Add new entities");
                Console.WriteLine("2. Show all entities");
                Console.WriteLine("3. Calculate students with ideal weight");
                Console.WriteLine("4. Demonstrate behaviors");
                Console.WriteLine("5. Save to file");
                Console.WriteLine("6. Load from file");
                Console.WriteLine("7. Delete all data");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEntitiesMenu();
                        break;
                    case "2":
                        ShowAllEntities();
                        break;
                    case "3":
                        CalculateIdealWeight();
                        break;
                    case "4":
                        DemonstrateBehaviors();
                        break;
                    case "5":
                        SaveToFile();
                        break;
                    case "6":
                        LoadFromFile();
                        break;
                    case "7":
                        DeleteAllData();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void AddEntitiesMenu()
        {
            var entities = new List<AbstractPerson>();

            Console.WriteLine("\n=== Add Entities ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Librarian");
            Console.WriteLine("3. Add Software Developer");
            Console.WriteLine("4. Back to main menu");

            while (true)
            {
                Console.Write("Choose entity type to add: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        entities.Add(CreateStudent());
                        break;
                    case "2":
                        entities.Add(CreateLibrarian());
                        break;
                    case "3":
                        entities.Add(CreateDeveloper());
                        break;
                    case "4":
                        if (entities.Any())
                        {
                            _repository.SaveToFile(_filePath, entities);
                            Console.WriteLine("Entities saved to file.");
                        }
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private Student CreateStudent()
        {
            Console.Write("Enter last name: ");
            var lastName = Console.ReadLine();

            Console.Write("Enter first name: ");
            var firstName = Console.ReadLine();

            Console.Write("Enter height (cm): ");
            var height = double.Parse(Console.ReadLine());

            Console.Write("Enter weight (kg): ");
            var weight = double.Parse(Console.ReadLine());

            Console.Write("Enter student ID: ");
            var studentId = Console.ReadLine();

            Console.Write("Enter passport series: ");
            var passportSeries = Console.ReadLine();

            Console.Write("Enter passport number: ");
            var passportNumber = Console.ReadLine();

            return new Student(lastName, firstName, height, weight, studentId, passportSeries, passportNumber);
        }

        private Librarian CreateLibrarian()
        {
            Console.Write("Enter last name: ");
            var lastName = Console.ReadLine();

            Console.Write("Enter first name: ");
            var firstName = Console.ReadLine();

            Console.Write("Enter library code: ");
            var libraryCode = Console.ReadLine();

            return new Librarian(lastName, firstName, libraryCode);
        }

        private SoftwareDeveloper CreateDeveloper()
        {
            Console.Write("Enter last name: ");
            var lastName = Console.ReadLine();

            Console.Write("Enter first name: ");
            var firstName = Console.ReadLine();

            Console.Write("Enter employee ID: ");
            var employeeId = Console.ReadLine();

            Console.Write("Enter programming language: ");
            var language = Console.ReadLine();

            return new SoftwareDeveloper(lastName, firstName, employeeId, language);
        }

        private void ShowAllEntities()
        {
            var entities = _repository.ReadFromFile(_filePath);

            if (!entities.Any())
            {
                Console.WriteLine("No entities found in file.");
                return;
            }

            Console.WriteLine("\n=== All Entities ===");
            foreach (var entity in entities)
            {
                Console.WriteLine(entity);
            }
        }

        private void CalculateIdealWeight()
        {
            var entities = _repository.ReadFromFile(_filePath);
            var students = entities.OfType<Student>().ToList();

            var idealWeightStudents = _studentService.FindStudentsWithIdealWeight(students);
            var count = _studentService.CountStudentsWithIdealWeight(students);

            Console.WriteLine($"\nNumber of students with ideal weight: {count}");

            if (idealWeightStudents.Any())
            {
                Console.WriteLine("\nStudents with ideal weight:");
                foreach (var student in idealWeightStudents)
                {
                    Console.WriteLine($"- {student.FirstName} {student.LastName}, " +
                                    $"Height: {student.Height}cm, Weight: {student.Weight}kg");
                }
            }
            else
            {
                Console.WriteLine("No students with ideal weight found.");
            }
        }

        private void DeleteAllData()
        {
            Console.Write("Are you sure you want to delete ALL data? (yes/no): ");
            var confirmation = Console.ReadLine()?.ToLower();

            if (confirmation == "yes")
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                    Console.WriteLine("All data has been deleted successfully!");
                }
                else
                {
                    Console.WriteLine("No data file found.");
                }
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        private void DemonstrateBehaviors()
        {
            var entities = _repository.ReadFromFile(_filePath);

            Console.WriteLine("\n=== Behavior Demonstration ===");

            var bicycleRiders = entities.OfType<IBicycleRider>();
            Console.WriteLine("\n--- Riding Bicycles ---");
            foreach (var rider in bicycleRiders)
            {
                rider.RideBicycle();
            }
        }

        private void SaveToFile()
        {
            var entities = _repository.ReadFromFile(_filePath);
            _repository.SaveToFile(_filePath, entities);
            Console.WriteLine("Data saved to file successfully.");
        }

        private void LoadFromFile()
        {
            var entities = _repository.ReadFromFile(_filePath);
            Console.WriteLine($"Loaded {entities.Count} entities from file.");
        }
    }
}