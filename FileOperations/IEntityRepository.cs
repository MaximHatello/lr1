using System.Collections.Generic;

namespace FileOperations.Interfaces
{
    public interface IEntityRepository<T> where T : class
    {
        void SaveToFile(string filePath, IEnumerable<T> entities);
        List<T> ReadFromFile(string filePath);
    }
}