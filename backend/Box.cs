namespace backend.Box
{
    using backend.Card;

    public class Box
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public Dictionary<string, Card> Card { get; set; } = new Dictionary<string, Card>();

        public void select()
        {
            // Select the box.
        }
    }
}