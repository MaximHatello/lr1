using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FileOperations.Interfaces;
using Entities;

namespace FileOperations
{
    public class FileEntityRepository<T> : IEntityRepository<T> where T : class
    {
        public void SaveToFile(string filePath, IEnumerable<T> entities)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    foreach (var entity in entities)
                    {
                        writer.WriteLine(SerializeEntity(entity));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error saving entities to file: {ex.Message}", ex);
            }
        }

        public List<T> ReadFromFile(string filePath)
        {
            var entities = new List<T>();

            if (!File.Exists(filePath))
                return entities;

            try
            {
                using (var reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var entity = DeserializeEntity(line);
                        if (entity != null)
                            entities.Add(entity);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error reading entities from file: {ex.Message}", ex);
            }

            return entities;
        }

        private string SerializeEntity(T entity)
        {
            if (entity is Student student)
            {
                return $"STUDENT|{student.LastName}|{student.FirstName}|{student.Height}|{student.Weight}|" +
                       $"{student.StudentId}|{student.PassportSeries}|{student.PassportNumber}";
            }
            else if (entity is Librarian librarian)
            {
                return $"LIBRARIAN|{librarian.LastName}|{librarian.FirstName}|{librarian.LibraryCode}";
            }
            else if (entity is SoftwareDeveloper developer)
            {
                return $"DEVELOPER|{developer.LastName}|{developer.FirstName}|{developer.EmployeeId}|{developer.ProgrammingLanguage}";
            }

            throw new NotSupportedException($"Entity type {entity.GetType().Name} is not supported for serialization");
        }

        private T DeserializeEntity(string line)
        {
            var parts = line.Split('|');
            if (parts.Length == 0) return null;

            try
            {
                switch (parts[0])
                {
                    case "STUDENT":
                        if (parts.Length == 8)
                        {
                            return (T)(object)new Student(
                                parts[1], parts[2],
                                double.Parse(parts[3]), double.Parse(parts[4]),
                                parts[5], parts[6], parts[7]
                            );
                        }
                        break;

                    case "LIBRARIAN":
                        if (parts.Length == 4)
                        {
                            return (T)(object)new Librarian(
                                parts[1], parts[2], parts[3]
                            );
                        }
                        break;

                    case "DEVELOPER":
                        if (parts.Length == 5)
                        {
                            return (T)(object)new SoftwareDeveloper(
                                parts[1], parts[2], parts[3], parts[4]
                            );
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deserializing entity: {ex.Message}");
            }

            return null;
        }
    }
}