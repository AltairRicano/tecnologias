import { Tv } from "./Tv.ts";
import { Radio } from "./Radio.ts";
import { ControlRemoto } from "./ControlRemoto.ts";
import { ControlRemotoAvanzado } from "./ControlRemotoAvanzado.ts";

const television = new Tv();
const radio = new Radio();

const controlTv = new ControlRemoto(television);
const controlRadio = new ControlRemoto(radio);

const controlTvPro = new ControlRemotoAvanzado(television);
const controlRadioPro = new ControlRemotoAvanzado(radio);

console.log("--- Probando Control Remoto Básico con TV ---");
controlTv.apagar();
controlTv.encender();
controlTv.cambiarVolumen(90);

console.log("\n--- Probando Control Remoto Avanzado con Radio ---");
controlRadioPro.encender(); 
controlRadioPro.cambiarVolumen(70); 
controlRadioPro.mute();
controlRadioPro.apagar(); 
 
