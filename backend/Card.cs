namespace backend.Card
{
    public class Card
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Directory { get; set; }

        public void open()
        {
            // Opens the directory link.
        }
    }
}