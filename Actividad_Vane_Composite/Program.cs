public class Program
{
    public static void Main()
    {
        IComponente ram = new Producto("Memoria RAM", 80m);
        IComponente cpu = new Producto("CPU", 220m);
        IComponente mouse = new Producto("Mouse", 25m);
        IComponente keybord = new Producto("Teclado inalambrico", 45m);
        IComponente cableHDMI = new Producto("Cable HDMI", 15m);

        Box pcBox = new Box("PC Box");
        Box peripherials = new Box("Perifericos");
        Box mainOrder = new Box("Caja principal");

        pcBox.Add(ram);
        pcBox.Add(cpu);
        
        peripherials.Add(mouse);
        peripherials.Add(keybord);
        
        mainOrder.Add(cableHDMI);

        mainOrder.Add(pcBox);
        mainOrder.Add(peripherials);

        System.Console.WriteLine("Calculo de cajas individuales.");
        System.Console.WriteLine($"Total de pc: {pcBox.CalculatePrice()}");
        System.Console.WriteLine($"Total de perifericos: {peripherials.CalculatePrice()}");

        System.Console.WriteLine("Calculo total del pedido principal.");
        System.Console.WriteLine($"Total del pedido principal: {mainOrder.CalculatePrice()}");
        mainOrder.Display();
    }
}