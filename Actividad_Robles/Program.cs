public class Program
{
    public static void Main()
    {
        Aprobador cadena = new Supervisor();
        cadena.SetSiguiente(new Gerente()).SetSiguiente(new Director()).SetSiguiente(new Jefe());

        cadena.Procesar(new Solicitud("Material de oficina", 3500));
        cadena.Procesar(new Solicitud("Licencias de software", 15000));
        cadena.Procesar(new Solicitud("Servidor nuevo", 80000));
        cadena.Procesar(new Solicitud("Remodelación", 250000));
    }
}