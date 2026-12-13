using System;
using System.Drawing;
using System.Globalization;
using System.Reflection.Metadata;

public class Casa
{
    public int Pisos{get; set;}
    public string Color{get; set;}
    public bool TieneTecho{get; set;}
    public bool TieneGarage{get; set;}
    public bool TieneAlberca{get; set;}
    public bool TieneJardin{get; set;}

    public Casa (int pisos)
    :this(pisos, "Blanco", true, false, false, false){}
    public Casa (int pisos, string color)
    :this(pisos, color, true, false, false, false){}
    public Casa (int pisos, string color, bool techo)
    :this(pisos, color, techo, false, false, false){}
    public Casa (int pisos, string color, bool techo, bool garage)
    :this(pisos, color, techo, garage, false, false){}
    public Casa (int pisos, string color, bool techo, bool garage, bool alberca)
    :this(pisos, color, techo, garage, alberca, false){}
    public Casa (int pisos, string color, bool techo, bool garage, bool alberca, bool jardin)
    {
        Pisos = pisos;
        Color = color;
        TieneTecho = techo;
        TieneGarage = garage;
        TieneAlberca = alberca;
        TieneJardin = jardin;
    }

    public decimal CalcularCosto()
    {
        decimal costo = 500000m * Pisos;
        if(TieneTecho) costo += 1000000m;
        if(TieneGarage) costo += 4000000m;
        if(TieneAlberca) costo += 1100000m;
        if(TieneJardin) costo += 1300000m;
        return costo;
    }

    public void Mostrar()
    {
        System.Console.WriteLine($"Casa con {Pisos} pisos | color {Color}");
        System.Console.WriteLine($"Techo {TieneTecho} | Garage {TieneGarage} | Alberca {TieneAlberca} | Jardin {TieneJardin}");
        System.Console.WriteLine($"Costo {CalcularCosto():c}");
    }
}

public class CasaConAlberca : Casa
{
    public CasaConAlberca (int pisos, string color)
        : base(pisos, color, true, false, true, false){}
}

public class CasaConGarage : Casa
{
    public CasaConGarage (int pisos, string color)
        : base(pisos, color, true, true, false, false){}
}

public class CasaConGarageYAlberca : Casa
{
    public CasaConGarageYAlberca (int pisos, string color)
        : base(pisos, color, true, true, true, false){}
}

class Program
{
    static Casa ConstruirCasaFamiliar()
    {
        Casa c = new Casa(2);
        c.Color = "Beige2";
        c.TieneTecho = true;
        c.TieneAlberca = false;
        c.TieneGarage = true;
        c.TieneJardin = true;
        if(c.Pisos <= 0 || !c.TieneTecho)
            throw new Exception("Casa invalida");
        return c;
    }

    static Casa ConstruirCasaVacacional()
    {
        Casa c = new Casa(2);
        c.Color = "Beige2";
        c.TieneTecho = true;
        c.TieneAlberca = true;
        c.TieneGarage = true;
        c.TieneJardin = true;
        if(c.Pisos <= 0 || !c.TieneTecho)
            throw new Exception("Casa invalida");
        return c;
    }

    static void Main()
    {
        System.Console.WriteLine("Constructor Telescopico");
        Casa lujo = new Casa(2);
        lujo.Mostrar();
        System.Console.WriteLine("SubClase");
        Casa conGarage = new CasaConGarage(1, "Azul");
        Casa conAlberca = new CasaConAlberca(1, "Rojo");
        conGarage.Mostrar();
        conAlberca.Mostrar();
        System.Console.WriteLine("Incosistencia");
        Casa i = new Casa(1);
        i.TieneTecho = false;
        i.TieneAlberca = true;
        i.Mostrar();
        System.Console.WriteLine("Duplicacion");
        ConstruirCasaFamiliar().Mostrar();
        ConstruirCasaVacacional().Mostrar();
    }
}