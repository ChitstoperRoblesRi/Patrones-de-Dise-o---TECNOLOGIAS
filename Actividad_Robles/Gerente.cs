public class Gerente : Aprobador
{
    public Gerente() : base("Gerente")
    {
    }
    public override bool PuedeAprobar(Solicitud s)
    {
        return s.Monto <= 20000;
    }
}