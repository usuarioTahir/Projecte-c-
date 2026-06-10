namespace GameVault.Models
{
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Desarrollador { get; set; } = "";
        public int FechaLanzamiento { get; set; }
        public string Plataforma { get; set; } = "";
        public string Genero { get; set; } = "";
        public double Nota { get; set; }
        public int HorasJugadas { get; set; }
        public string Estado { get; set; } = "SinEmpezar";
        public string UrlPortada { get; set; } = "";

        public virtual string ObtenerResumen()
        {
            return $"{Titulo} ({Plataforma}) - {Estado}";
        }

        public string ObtenerEstadoTexto() => Estado switch
        {
            "SinEmpezar" => "Sin empezar",
            "EnProgreso" => "En progreso",
            "Completado" => "Completado",
            _ => "Desconocido"
        };
    }
}