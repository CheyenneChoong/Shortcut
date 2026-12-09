using System.Text.Json;
using backend.Setup;
using backend.Box;
using backend.Create;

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
            };
            string jsonString = JsonSerializer.Serialize(newSetup, new JsonSerializerOptions { WriteIndented = true });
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
            Dictionary<string, Box> newBoxList = new Dictionary<string, Box>();
            string jsonString = JsonSerializer.Serialize(newBoxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("directory.json", jsonString);
        }

        Create create = new Create();
        create.card("directory.json", "20261209170105", "Card 3", "Link 3");
        Console.WriteLine("Code executed with no compiling error.");
    }
}