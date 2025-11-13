using System.Collections.Generic;

namespace TCheckAPI.Interfaces
{
    public interface IFileReaderService
    {
        Task<List<T>> ReadAllLinesAsync<T>(string filePath);
    }
}
