using GameVault.Data;
using GameVault.Models;
using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;

namespace GameVault.Services
{
    public class JuegoService
    {
        private readonly DatabaseHelper _db;

        private Stack<Juego> _historialVisitados = new();
        private Queue<Juego> _colaPendientes = new();

        public JuegoService(DatabaseHelper db)
        {
            _db = db;
        }

        public bool ValidarNota(string nota)
        {
            return Regex.IsMatch(nota.Trim(), @"^\d{1,2}(\.\d{1,2})?$");
        }

        public bool ValidarUrl(string url)
        {
            return Regex.IsMatch(url.Trim(), @"^https?://[^\s]+$");
        }

        public string NormalizarTitulo(string titulo)
        {
            titulo = Regex.Replace(titulo.Trim(), @"\s+", " ");
            titulo = Regex.Replace(titulo, @"[^\w\s\-\:\'\.]", "");
            return titulo;
        }

        public List<Juego> ObtenerTodos()
        {
            var lista = new List<Juego>();
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Juegos ORDER BY Titulo";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(LeerJuego(reader));
            }
            return lista;
        }

        public Juego? ObtenerPorId(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Juegos WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LeerJuego(reader) : null;
        }

        public void Insertar(Juego j)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Juegos
                (Titulo, Desarrollador, FechaLanzamiento, Plataforma, Genero,
                 Nota, HorasJugadas, Estado, UrlPortada)
                VALUES
                ($titulo, $dev, $fecha, $plat, $gen,
                 $nota, $horas, $estado, $url)";

            cmd.Parameters.AddWithValue("$titulo", j.Titulo ?? "");
            cmd.Parameters.AddWithValue("$dev", (object?)j.Desarrollador ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$fecha", j.FechaLanzamiento);
            cmd.Parameters.AddWithValue("$plat", (object?)j.Plataforma ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$gen", (object?)j.Genero ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$nota", j.Nota);
            cmd.Parameters.AddWithValue("$horas", j.HorasJugadas);
            cmd.Parameters.AddWithValue("$estado", j.Estado ?? "SinEmpezar");
            cmd.Parameters.AddWithValue("$url", (object?)j.UrlPortada ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Juego j)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Juegos SET
                    Titulo = $titulo,
                    Desarrollador = $dev,
                    FechaLanzamiento = $fecha,
                    Plataforma = $plat,
                    Genero = $gen,
                    Nota = $nota,
                    HorasJugadas = $horas,
                    Estado = $estado,
                    UrlPortada = $url
                WHERE Id = $id";

            cmd.Parameters.AddWithValue("$titulo", j.Titulo ?? "");
            cmd.Parameters.AddWithValue("$dev", (object?)j.Desarrollador ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$fecha", j.FechaLanzamiento);
            cmd.Parameters.AddWithValue("$plat", (object?)j.Plataforma ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$gen", (object?)j.Genero ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$nota", j.Nota);
            cmd.Parameters.AddWithValue("$horas", j.HorasJugadas);
            cmd.Parameters.AddWithValue("$estado", j.Estado ?? "SinEmpezar");
            cmd.Parameters.AddWithValue("$url", (object?)j.UrlPortada ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$id", j.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Juegos WHERE Id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public void MarcarEstado(int id, string estado)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Juegos SET Estado = $estado WHERE Id = $id";
            cmd.Parameters.AddWithValue("$estado", estado);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Juego> Filtrar(string? titulo = null, string? genero = null, string? plataforma = null)
        {
            var juegos = ObtenerTodos();
            return juegos
                .Where(j => string.IsNullOrEmpty(titulo) || j.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase))
                .Where(j => string.IsNullOrEmpty(genero) || j.Genero == genero)
                .Where(j => string.IsNullOrEmpty(plataforma) || j.Plataforma == plataforma)
                .OrderBy(j => j.Titulo)
                .ToList();
        }

        public List<string> ObtenerGeneros()
        {
            return ObtenerTodos().Select(j => j.Genero).Distinct().OrderBy(g => g).ToList();
        }

        public List<string> ObtenerPlataformas()
        {
            return ObtenerTodos().Select(j => j.Plataforma).Distinct().OrderBy(p => p).ToList();
        }

        public double PorcentajeCompletados()
        {
            var todos = ObtenerTodos();
            if (!todos.Any()) return 0;
            return todos.Count(j => j.Estado == "Completado") * 100.0 / todos.Count;
        }

        public int TotalHoras() => ObtenerTodos().Sum(j => j.HorasJugadas);

        public double NotaMedia() => ObtenerTodos().Any() ? ObtenerTodos().Average(j => j.Nota) : 0;

        public string GeneroFavorito()
        {
            return ObtenerTodos()
                .GroupBy(j => j.Genero)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "N/A";
        }

        public string PlataformaFavorita()
        {
            return ObtenerTodos()
                .GroupBy(j => j.Plataforma)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "N/A";
        }

        public List<Juego> Top5()
        {
            return ObtenerTodos().OrderByDescending(j => j.Nota).Take(5).ToList();
        }

        public (string[] plataformas, string[] generos, int[,] matriz) ObtenerMatriz()
        {
            var juegos = ObtenerTodos();
            var plataformas = juegos.Select(j => j.Plataforma).Distinct().OrderBy(p => p).ToArray();
            var generos = juegos.Select(j => j.Genero).Distinct().OrderBy(g => g).ToArray();
            var matriz = new int[plataformas.Length, generos.Length];
            for (int i = 0; i < plataformas.Length; i++)
                for (int k = 0; k < generos.Length; k++)
                    matriz[i, k] = juegos.Count(j => j.Plataforma == plataformas[i] && j.Genero == generos[k]);
            return (plataformas, generos, matriz);
        }

        public void RegistrarVisita(Juego j) => _historialVisitados.Push(j);

        public List<Juego> ObtenerHistorial() => _historialVisitados.ToList();

        public void AgregarPendiente(int juegoId)
        {
            var j = ObtenerPorId(juegoId);
            if (j == null) return;
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Pendientes (JuegoId, Titulo, UrlPortada, Plataforma, Orden)
                SELECT $id, $titulo, $url, $plat,
                       COALESCE((SELECT MAX(Orden) FROM Pendientes), 0) + 1";
            cmd.Parameters.AddWithValue("$id", j.Id);
            cmd.Parameters.AddWithValue("$titulo", j.Titulo);
            cmd.Parameters.AddWithValue("$url", (object?)j.UrlPortada ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$plat", (object?)j.Plataforma ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public List<Juego> ObtenerPendientes()
        {
            var lista = new List<Juego>();
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT JuegoId FROM Pendientes ORDER BY Orden";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var j = ObtenerPorId(reader.GetInt32(0));
                if (j != null) lista.Add(j);
            }
            return lista;
        }

        public void EliminarPendiente(int juegoId)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Pendientes WHERE JuegoId = $id";
            cmd.Parameters.AddWithValue("$id", juegoId);
            cmd.ExecuteNonQuery();
        }

        private Juego LeerJuego(SqliteDataReader r)
        {
            return new Juego
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Titulo = r.GetString(r.GetOrdinal("Titulo")),
                Desarrollador = r.IsDBNull(r.GetOrdinal("Desarrollador")) ? "" : r.GetString(r.GetOrdinal("Desarrollador")),
                FechaLanzamiento = r.IsDBNull(r.GetOrdinal("FechaLanzamiento")) ? 0 : r.GetInt32(r.GetOrdinal("FechaLanzamiento")),
                Plataforma = r.IsDBNull(r.GetOrdinal("Plataforma")) ? "" : r.GetString(r.GetOrdinal("Plataforma")),
                Genero = r.IsDBNull(r.GetOrdinal("Genero")) ? "" : r.GetString(r.GetOrdinal("Genero")),
                Nota = r.IsDBNull(r.GetOrdinal("Nota")) ? 0 : r.GetDouble(r.GetOrdinal("Nota")),
                HorasJugadas = r.IsDBNull(r.GetOrdinal("HorasJugadas")) ? 0 : r.GetInt32(r.GetOrdinal("HorasJugadas")),
                Estado = r.IsDBNull(r.GetOrdinal("Estado")) ? "SinEmpezar" : r.GetString(r.GetOrdinal("Estado")),
                UrlPortada = r.IsDBNull(r.GetOrdinal("UrlPortada")) ? "" : r.GetString(r.GetOrdinal("UrlPortada"))
            };
        }
    }
}