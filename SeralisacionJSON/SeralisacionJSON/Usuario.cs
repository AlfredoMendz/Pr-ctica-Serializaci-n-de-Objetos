using System.Text.Json.Serialization;

namespace SeralisacionJSON
{
    public class Usuario
    {
        public string Nombre { get; set; }


        [JsonIgnore]
        public string Clave { get; set; }
    }
}
