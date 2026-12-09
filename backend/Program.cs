using System;
using System.Text.Json;
using backend.Setup;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Main aimed for backend development.");
        string cacheLink = @"cache.json";
        FileInfo check = new FileInfo(cacheLink);
        if (check.Exists)
        {
            Console.WriteLine("File exists.");
        } else
        {
            Setup setup = new Setup
            {
                Data = @"directory.json",
                LastAccessed = {},
            };

            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            string jsonString = JsonSerializer.Serialize(setup, options);
            Console.WriteLine(jsonString);
            File.WriteAllText("cache.json", jsonString);
        }
    }
}