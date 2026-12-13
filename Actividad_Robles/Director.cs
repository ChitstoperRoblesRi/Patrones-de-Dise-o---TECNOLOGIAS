public class Director : Aprobador
{
    public Director() : base("Director")
    {
    }
    public override bool PuedeAprobar(Solicitud s)
    {
        return s.Monto <= 100000;
    }
}