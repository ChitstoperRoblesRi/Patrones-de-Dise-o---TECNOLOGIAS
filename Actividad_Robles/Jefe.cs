public class Jefe : Aprobador
{
    public Jefe() : base("Jefe"){}

    public override bool PuedeAprobar(Solicitud s)
    {
        return true;
    }
}