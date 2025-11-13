using CsvHelper;
using System.Globalization;
using System.IO;
using TCheckAPI.Interfaces;
using System.Collections.Generic;

namespace TCheckAPI.Services
{
    public class CSVFileReaderService : IFileReaderService
    {
        public async Task<List<T>> ReadAllLinesAsync<T>(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                // Optional: Register a class map if property names don't match headers
                // csv.Context.RegisterClassMap<MyCsvRecordMap>(); 

                var records = csv.GetRecords<T>().ToList();
                return records;
            }
        }
    }
}
