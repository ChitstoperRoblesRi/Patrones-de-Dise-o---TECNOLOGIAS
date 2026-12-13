package Refactory;
public class NivelBosque extends NivelA{
    public NivelBosque(){
        super("bosque oscuro");
    }
    
    @Override
    public Enemigo crearEnemigo(){
        return new Lobo();
    }
}