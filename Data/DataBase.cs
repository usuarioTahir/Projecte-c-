using Microsoft.Data.Sqlite;

namespace GameVault.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
        }

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        public void InicializarBaseDatos()
        {
            using var conn = GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Juegos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titulo TEXT NOT NULL,
                    Desarrollador TEXT,
                    FechaLanzamiento INTEGER,
                    Plataforma TEXT,
                    Genero TEXT,
                    Nota REAL,
                    HorasJugadas INTEGER,
                    Estado TEXT DEFAULT 'SinEmpezar',
                    UrlPortada TEXT
                );

                CREATE TABLE IF NOT EXISTS Pendientes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    JuegoId INTEGER,
                    Titulo TEXT,
                    UrlPortada TEXT,
                    Plataforma TEXT,
                    Orden INTEGER
                );
            ";
            cmd.ExecuteNonQuery();
        }
    }
}