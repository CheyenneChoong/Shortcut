using System.Text.Json;
using backend.Setup;
using backend.Box;
using backend.Read;
using backend.Card;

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
        
        Read read = new Read();
        List<Card> testBox = read.cardList("directory.json", "20261209170219");
        string test = JsonSerializer.Serialize(testBox);
        Console.WriteLine(test);
        Console.WriteLine("Code executed with no compiling error.");
    }
}