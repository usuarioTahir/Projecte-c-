namespace GameVault.Models
{
    public class JuegoFisico : Juego
    {
        public string EstadoDisco { get; set; } = "Bueno";
        public bool TieneEstuche { get; set; } = true;
        public string Edicion { get; set; } = "Estándar";

        public override string ObtenerResumen()
        {
            return base.ObtenerResumen() + $" | Disco: {EstadoDisco}";
        }
    }
}