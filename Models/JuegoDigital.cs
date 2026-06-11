namespace GameVault.Models
{
    public class JuegoDigital : Juego
    {
        public string PlataformaDescarga { get; set; } = "";
        public double TamanyoGB { get; set; }

        public override string ObtenerResumen()
        {
            return base.ObtenerResumen() + $" | {PlataformaDescarga} ({TamanyoGB} GB)";
        }
    }
}