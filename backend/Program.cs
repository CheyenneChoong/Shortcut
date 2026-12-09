using System.Text.Json;
using backend.Setup;
using backend.Box;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Main aimed for backend development.");
        string cacheLink = @"cache.json";
        FileInfo check = new FileInfo(cacheLink);
        if (check.Exists)
        {
            Console.WriteLine("File cache.json exists.");
        } else
        {
            Setup newSetup = new Setup
            {
                Data = @"directory.json",
                LastAccessed = {},
            };

            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            string jsonString = JsonSerializer.Serialize(newSetup, options);
            File.WriteAllText("cache.json", jsonString);
        }

        var cacheJson = File.ReadAllText(@"cache.json");
        Setup? setup = JsonSerializer.Deserialize<Setup>(cacheJson);
        if (setup == null)
        {
            Environment.Exit(1);
        }

        string directoryLink = setup.Data ?? "";
        check = new FileInfo(directoryLink);
        if (check.Exists)
        {
            Console.WriteLine("File directory.json exists.");
        } else
        {
            List<Box>? newBoxList = null;
            var options = new JsonSerializerOptions();
            options.WriteIndented = true;
            string jsonString = JsonSerializer.Serialize(newBoxList, options);
            File.WriteAllText("directory.json", jsonString);
        }

        var directoryJson = File.ReadAllText(directoryLink);
        var boxList = JsonSerializer.Deserialize<Box>(directoryJson);
    }
}