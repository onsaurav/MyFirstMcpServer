using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MyFirstMcpServer
{
    /// <summary>
    /// CRUD tools over the Book table. These are auto-discovered by the MCP server
    /// and become callable by an AI client.
    /// </summary>
    [McpServerToolType]
    public static class BookTools
    {
        [McpServerTool, Description("Returns the full list of books in the database.")]
        public static List<Book> GetBooks() => BookRepository.GetAll();

        [McpServerTool, Description("Returns a single book by its id, or null if not found.")]
        public static Book? GetBook(
            [Description("The id of the book")] long id)
            => BookRepository.GetById(id);

        [McpServerTool, Description("Adds a new book and returns it with its generated id.")]
        public static Book AddBook(
            [Description("The book's name/title")] string name,
            [Description("The book's price")] double price)
            => BookRepository.Add(name, price);

        [McpServerTool, Description("Updates an existing book's name and price. Returns a status message.")]
        public static string UpdateBook(
            [Description("The id of the book to update")] long id,
            [Description("The new name/title")] string name,
            [Description("The new price")] double price)
            => BookRepository.Update(id, name, price)
                ? $"Book {id} updated."
                : $"No book found with id {id}.";

        [McpServerTool, Description("Deletes a book by its id. Returns a status message.")]
        public static string DeleteBook(
            [Description("The id of the book to delete")] long id)
            => BookRepository.Delete(id)
                ? $"Book {id} deleted."
                : $"No book found with id {id}.";
    }
}
