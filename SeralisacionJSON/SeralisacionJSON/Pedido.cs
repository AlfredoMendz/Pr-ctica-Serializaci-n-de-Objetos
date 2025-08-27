namespace SeralisacionJSON
{
    public class Pedido
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public List<Producto> Productos { get; set; }
        
    }
}
