
namespace backend.Setup
{
    using backend.Card;
    public class Setup
    {
        public string Data { get; set; } = "";
        public Dictionary<string, Card> LastAccessed{ get; set; } = new Dictionary<string, Card>();
    }
}