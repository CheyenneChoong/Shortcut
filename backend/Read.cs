using System.Text.Json;

namespace backend.Read
{
    using backend.Box;
    using backend.Card;
    using backend.Setup;

    public class Read
    {
        public List<Box> boxList(string directory)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxDict = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            List<Box> boxList = new List<Box>();
            foreach (string key in boxDict.Keys)
            {
                boxList.Add(boxDict[key]);
            }
            return boxList;
        }

        public List<Card> cardList(string directory, string boxId)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            List<Card> cardList = new List<Card>();
            foreach (string key in boxList[boxId].Card.Keys)
            {
                cardList.Add(boxList[boxId].Card[key]);
            }
            return cardList;
        }

        public List<Card> lastAccessed()
        {
            var cacheJson = File.ReadAllText(@"cache.json");
            Setup setup = JsonSerializer.Deserialize<Setup>(cacheJson) ?? new Setup();
            return setup.LastAccessed;
        }
    }
}