namespace backend.Update
{
    using System.Text.Json;
    using backend.Box;
    using backend.Card;
    using backend.Setup;

    public class Update
    {
        public void updateBox(string directory, string boxId, string name)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            boxList[boxId].Name = name;
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);
        }

        public void updateCard(string directory, string boxId, string cardId, string key, string change)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            if (key.Equals("Name"))
            {
                boxList[boxId].Card[cardId].Name = change;
            } else if (key.Equals("Link"))
            {
                boxList[boxId].Card[cardId].Link = change;
            }
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);
        }

        public void updateLastAccessed(Card card)
        {
            var cacheJson = File.ReadAllText(@"cache.json");
            Setup setup = JsonSerializer.Deserialize<Setup>(cacheJson) ?? new Setup();
            setup.LastAccessed.Insert(0, card);
            if (setup.LastAccessed.Count > 5)
            {
                setup.LastAccessed.RemoveAt(5);
            }
            string jsonString = JsonSerializer.Serialize(setup, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(@"cache.json", jsonString); 
        }

        public void deleteBox(string directory, string boxId)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            List<string> keys = boxList[boxId].Card.Keys.ToList();
            foreach (string key in keys)
            {
                deleteCard(directory, boxId, key);
            }
            boxList.Remove(boxId);
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);
        }

        public void deleteCard(string directory, string boxId, string cardId)
        {
            var directoryJson = File.ReadAllText(directory);
            Dictionary<string, Box> boxList = JsonSerializer.Deserialize<Dictionary<string, Box>>(directoryJson) ?? new Dictionary<string, Box>();
            boxList[boxId].Card.Remove(cardId);
            string jsonString = JsonSerializer.Serialize(boxList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(directory, jsonString);

            var cacheJson = File.ReadAllText(@"cache.json");
            Setup setup = JsonSerializer.Deserialize<Setup>(cacheJson) ?? new Setup();
            List<Card> cardRemoveList = new List<Card>();
            foreach (Card current in setup.LastAccessed)
            {
                if (current.Id.Equals(cardId))
                {
                    cardRemoveList.Add(current);
                }
            }
            foreach (Card current in cardRemoveList)
            {
                setup.LastAccessed.Remove(current);
            }
            jsonString = JsonSerializer.Serialize(setup, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(@"cache.json", jsonString);
        }
    }
}