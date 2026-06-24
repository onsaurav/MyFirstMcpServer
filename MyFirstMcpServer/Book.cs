namespace MyFirstMcpServer
{
    /// <summary>A book record stored in the SQLite database.</summary>
    public class Book
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
    }
}
