export class ControlRemoto {
    dispositivo;
    constructor(dispositivo) {
        this.dispositivo = dispositivo;
    }
    encender() {
        this.dispositivo.encender();
    }
    apagar() {
        this.dispositivo.apagar();
    }
    cambiarVolumen(volumen) {
        this.dispositivo.cambiarVolumen(volumen);
    }
}
