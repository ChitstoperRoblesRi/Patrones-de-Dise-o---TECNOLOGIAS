export class Radio {
    estaEncendido = false;
    volumenActual = 10;
    encender() {
        if (this.estaEncendido) {
            console.log("la radio ya está encendida");
            return;
        }
        console.log("Encendiendo la radio");
        this.estaEncendido = true;
    }
    apagar() {
        if (!this.estaEncendido) {
            console.log("la radio ya está apagada");
            return;
        }
        console.log("Apagando la TV");
        this.estaEncendido = false;
    }
    cambiarVolumen(volumen) {
        if (this.estaEncendido) {
            this.volumenActual = volumen;
            console.log(`El volumen ahora es: ${this.volumenActual}`);
        }
    }
}
