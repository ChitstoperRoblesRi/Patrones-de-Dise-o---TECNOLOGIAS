package Refactory;
public class NivelCastillo extends NivelA{
    public NivelCastillo(){
        super("bosque oscuro");
    }
    
    @Override
    public Enemigo crearEnemigo(){
        return new Esqueleto();
    }
}