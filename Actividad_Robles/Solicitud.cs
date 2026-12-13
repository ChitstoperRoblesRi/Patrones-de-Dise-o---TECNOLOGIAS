public class Solicitud
{
    public readonly string concepto;
    public string Concepto{get{return concepto;}}
    public readonly double monto;
    public double Monto{get{return monto;}}
    public Solicitud(string concepto, double monto)
    {
        this.concepto = concepto;
        this.monto = monto;
    }
}