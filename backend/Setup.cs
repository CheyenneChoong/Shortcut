
namespace backend.Setup
{
    using backend.Card;
    public class Setup
    {
        public string Data { get; set; } = "";
        public List<Card> LastAccessed{ get; set; } = new List<Card>();
    }
}