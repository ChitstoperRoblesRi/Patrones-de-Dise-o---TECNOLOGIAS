package Refactory;
public class NivelVolcan extends NivelA{
    public NivelVolcan(){
        super("bosque oscuro");
    }
    
    @Override
    public Enemigo crearEnemigo(){
        return new Dragon();
    }
}