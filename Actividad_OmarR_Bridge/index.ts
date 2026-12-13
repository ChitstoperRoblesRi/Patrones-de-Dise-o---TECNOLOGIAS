import { ControlRemoto } from "./ControlRemoto";
import { ControlRemotoAvanzado } from "./ControlRemotoAvanzado";
import { Radio } from "./Radio";
import { Tv } from "./Tv";

const television = new Tv();
const radio = new Radio();

const controlTv = new ControlRemoto(television);
const controlRadio = new ControlRemoto(radio);

const controlTelevisionPro = new ControlRemotoAvanzado(television);
const controlRadioPro = new ControlRemotoAvanzado(radio);


controlTv.apagar();
controlTv.encender();
controlTv.cambiarVolumen(90);

controlRadioPro.encender();
controlRadioPro.cambiarVolumen(90);
controlRadioPro.mute();