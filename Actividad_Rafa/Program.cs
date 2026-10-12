public class Program
{
    public static void Main()
    {
        IAlmacen almacenGlobal = AlmacenCentarl.Instancia;

        Inventario empleadoInventario = new Inventario(almacenGlobal);
        Venta empleadoVenta = new Venta(almacenGlobal);

        empleadoInventario.RegistrarProducto("Coca", 1, 20.00, 10);
        empleadoInventario.RegistrarProducto("Azucar", 2, 20.00, 10);
        empleadoInventario.RegistrarProducto("BubuLubu", 3, 20.00, 10);
        empleadoInventario.RegistrarProducto("Pepsi", 4, 20.00, 10);

        empleadoVenta.CobrarProducto(1, 4);
        empleadoVenta.CobrarProducto(2, 4);
        empleadoVenta.CobrarProducto(3, 18);

        var instancia1 = AlmacenCentarl.Instancia;
        var instancia2 = AlmacenCentarl.Instancia;

        if(ReferenceEquals(instancia1, instancia2))
        {
            System.Console.WriteLine("Ambos apuntan a la misma instancia");
        }
    }
}
