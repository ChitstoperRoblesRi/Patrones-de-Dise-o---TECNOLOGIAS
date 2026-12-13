public interface IAlmacen
{
    List<Producto> ObtenerProducto();
    Producto BuscarProducto(int codigo);
    bool AgregarProducto(Producto producto);
}