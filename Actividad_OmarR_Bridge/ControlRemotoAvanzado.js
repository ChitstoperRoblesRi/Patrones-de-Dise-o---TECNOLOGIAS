import { ControlRemoto } from "./ControlRemoto";
export class ControlRemotoAvanzado extends ControlRemoto {
    mute() {
        this.dispositivo.cambiarVolumen(0);
        console.log("Esta muteado");
    }
}
