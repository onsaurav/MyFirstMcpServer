using Microsoft.Data.Sqlite;

namespace MyFirstMcpServer
{
    /// <summary>
    /// Lightweight data-access layer for the <see cref="Book"/> table backed by a
    /// local SQLite database file. Connections are opened per call; SQLite handles
    /// concurrency through file locking, which is sufficient for this single-process server.
    /// </summary>
    public static class BookRepository
    {
        // The database lives next to the built assembly so it survives across runs.
        private static readonly string DbPath =
            Path.Combine(AppContext.BaseDirectory, "books.db");

        private static readonly string ConnectionString =
            new SqliteConnectionStringBuilder { DataSource = DbPath }.ToString();

        /// <summary>Creates the Book table if it does not already exist.</summary>
        public static void Initialize()
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS Book (
                    Id    INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name  TEXT    NOT NULL,
                    Price REAL    NOT NULL
                );
                """;
            command.ExecuteNonQuery();
        }

        public static List<Book> GetAll()
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Price FROM Book ORDER BY Id;";

            var books = new List<Book>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                books.Add(ReadBook(reader));
            return books;
        }

        public static Book? GetById(long id)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Price FROM Book WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            return reader.Read() ? ReadBook(reader) : null;
        }

        /// <summary>Inserts a new book and returns it with the generated Id.</summary>
        public static Book Add(string name, double price)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT INTO Book (Name, Price) VALUES ($name, $price); SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$price", price);

            var newId = (long)command.ExecuteScalar()!;
            return new Book { Id = newId, Name = name, Price = price };
        }

        /// <summary>Updates an existing book. Returns false if no book with that Id exists.</summary>
        public static bool Update(long id, string name, double price)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                "UPDATE Book SET Name = $name, Price = $price WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$price", price);

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>Deletes a book. Returns false if no book with that Id exists.</summary>
        public static bool Delete(long id)
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Book WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);

            return command.ExecuteNonQuery() > 0;
        }

        private static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        private static Book ReadBook(SqliteDataReader reader) => new()
        {
            Id = reader.GetInt64(0),
            Name = reader.GetString(1),
            Price = reader.GetDouble(2),
        };
    }
}
