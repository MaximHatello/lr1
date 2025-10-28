using System;
using System.IO;
using FileOperations;
using FileOperations.Interfaces;
using Entities;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            if (!Directory.Exists(dataDirectory))
                Directory.CreateDirectory(dataDirectory);

            var filePath = Path.Combine(dataDirectory, "entities.txt");

            
            IEntityRepository<AbstractPerson> repository = new FileEntityRepository<AbstractPerson>();

            var menu = new ConsoleMenu(repository, filePath);
            menu.ShowMainMenu();

            Console.WriteLine("Thank you for using University Management System!");
        }
    }
}