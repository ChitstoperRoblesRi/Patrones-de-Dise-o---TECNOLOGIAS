public abstract class Aprobador
{
    private Aprobador Siguiente;
    private readonly string Cargo;
    public Aprobador(string cargo)
    {   
        Cargo = cargo;
    }
    public Aprobador SetSiguiente(Aprobador siguiente)
    {
        Siguiente = siguiente;
        return siguiente;
    }
    public void Procesar(Solicitud s)
    {
        if (PuedeAprobar(s)) {
            System.Console.WriteLine($"{Cargo} aprobó {s.Concepto} por {s.Monto}.");
        } else if (Siguiente != null) {
            System.Console.WriteLine($"{Cargo} no puede aprobar {s.Monto} -> pasa al siguiente.");
            Siguiente.Procesar(s);
        } else {
            System.Console.WriteLine($"RECHAZADA \"{s.Concepto}\": Excede todos los limites.");
        }
    }
    public abstract bool PuedeAprobar(Solicitud s);
}