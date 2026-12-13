using System.Collections.Concurrent;
using System.Diagnostics.Contracts;

public class Casa
{
    public Casa()
    {
        
    }

    public int Pisos{get; set;}
    public string Color{get; set;} = "Sin definir";
    public string Material{get; set;} = "Sin definir";
    public bool TieneTecho{get; set;}
    public string TipoTecho{get; set;} = "No tiene";
    public bool TieneGaraje{get; set;}
    public bool Jardin{get; set;}
    public bool TieneAlberca{get; set;}

    public void Mostrar()
    {
        System.Console.WriteLine("Mi casa tiene: ");
        System.Console.WriteLine($"Casa tiene {Pisos} piso(s), es de color {Color}");
        System.Console.WriteLine($"Casa es de {Material}");
        System.Console.WriteLine($"Casa {TieneTecho} y es de {TipoTecho}");
        System.Console.WriteLine($"Casa con garage {TieneGaraje} ");
        System.Console.WriteLine($"Casa tiene jardin {Jardin}");
        System.Console.WriteLine($"Casa tiene alberca {TieneAlberca}");
    }
}