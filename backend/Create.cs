using System.Text.Json;

namespace backend.Create
{
    using backend.Box;
    using backend.Card;

    public class Create
    {
        public void box(string directory, string name)
        {
            DateTime now = DateTime.Now;
            string id = now.ToString("yyyyMMddHHmmss");
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            boxList.Add(id, new Box{ Id = id, Name = name});
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);
        }

        public void card(string directory, string boxId, string name, string link)
        {
            DateTime now = DateTime.Now;
            string id = now.ToString("yyyyMMddHHmmss");
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            boxList[boxId].Card.Add(id, new Card{ Id = id, Name = name, Link = link});
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);
        }
    }
}