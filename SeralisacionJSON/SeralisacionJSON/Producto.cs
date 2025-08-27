using System.Text.Json.Serialization;

namespace SeralisacionJSON
{
    public class Producto
    {
        [JsonPropertyName("codigo")]
        public int Id { get; set; }

        [JsonPropertyName("descripcion")]
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
