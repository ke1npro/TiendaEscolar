namespace Entity
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public string Cliente { get; set; }
        public float Subtotal { get; set; }
        public float Descuento { get; set; }
        public float Total { get; set; }
        public Venta(){}
        public Venta(int Id,string cliente,float subtotal,float desc,float total)
        {
            IdVenta = Id;
            Cliente = cliente;
            Subtotal = subtotal;
            Descuento = desc;
            Total = total;
        }
        
    }
}
