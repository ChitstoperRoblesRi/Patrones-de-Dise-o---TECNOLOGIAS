import { Dispositivo } from "./Dispositivo";

export class Tv implements Dispositivo{
    private estaEncendido = false;
    private volumenActual = 10;

    encender() : void{
        if(this.estaEncendido){
            console.log("la TV ya está encendida");
            return;
        }
        console.log("Encendiendo la TV")
        this.estaEncendido = true;
    }

    apagar() : void{
        if(!this.estaEncendido){
            console.log("la TV ya está apagada");
            return;
        }
        console.log("Apagando la TV")
        this.estaEncendido = false;
    }

    cambiarVolumen(volumen : number) : void{
        if(this.estaEncendido){
            this.volumenActual = volumen;
            console.log(`El volumen ahora es: ${this.volumenActual}`);
        }
    }
}