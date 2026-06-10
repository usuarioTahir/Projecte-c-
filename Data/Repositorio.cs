namespace GameVault.Data
{
    // Clase genérica de resultado — devuelve datos o error de forma uniforme
    public class Resultado<T>
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = "";
        public T? Datos { get; set; }

        public static Resultado<T> Ok(T datos) =>
            new Resultado<T> { Exito = true, Datos = datos };

        public static Resultado<T> Error(string mensaje) =>
            new Resultado<T> { Exito = false, Mensaje = mensaje };
    }

    // Repositorio genérico
    public class Repositorio<T> where T : class
    {
        private readonly List<T> _items = new();

        public void Agregar(T item) => _items.Add(item);

        public void Eliminar(T item) => _items.Remove(item);

        public List<T> ObtenerTodos() => _items.ToList();

        public T? ObtenerPorIndice(int index) =>
            index >= 0 && index < _items.Count ? _items[index] : null;

        public int Contar() => _items.Count;
    }
}