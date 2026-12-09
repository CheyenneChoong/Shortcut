namespace backend.Box
{
    using backend.Card;

    public class Box
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public List<Card>? Card { get; set; }

        public void select()
        {
            // Select the box.
        }
    }
}