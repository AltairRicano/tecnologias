import { ControlRemoto } from "./ControlRemoto.ts";

export class ControlRemotoAvanzado extends ControlRemoto {
	mute() : void {
		this.dispositivo.cambiarVolumen(0);
		console.log("El dispositivo ha sido silenciado (mute)");  
	}	
}

