public class Supervisor : Aprobador
{
    public Supervisor() : base("Supervisor")
    {
    }
    public override bool PuedeAprobar(Solicitud s)
    {
        return s.Monto <= 5000;
    }
}