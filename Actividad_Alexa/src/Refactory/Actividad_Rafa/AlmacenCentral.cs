public class AlmacenCentarl : IAlmacen
{
    private List<Producto> _productos;
    private static readonly Lazy<AlmacenCentarl> _instancia =
        new Lazy<AlmacenCentarl>(()=> new AlmacenCentarl());

    public static AlmacenCentarl Instancia => _instancia.Value;

    private AlmacenCentarl()
    {
        System.Console.WriteLine("Creando el almacen");
        _productos = new List<Producto>();
    }

    public List<Producto> ObtenerProducto()=> _productos;
    public Producto BuscarProducto(int codigo) => _productos.FirstOrDefault(p => p.Codigo == codigo);
    public bool AgregarProducto(Producto producto)
    {
        if(BuscarProducto(producto.Codigo) == null)
        {
            _productos.Add(producto);
            return true;
        }
        return false;
    }
}