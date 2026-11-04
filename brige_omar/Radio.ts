

import type { Dispositivo } from "./Dispositivo.ts";

export class Radio implements Dispositivo {
	private estaEncendido = false; 
	private volumenActual = 10;

	encender() : void{
		if( this.estaEncendido ) {
			console.log("La Radio ya está encendida"); 
			return;
		}
		console.log("Encendiendo la Radio");
		this.estaEncendido = true;
	}

	apagar() : void{
		if( !this.estaEncendido ) {
			console.log("La Radio ya está apagada"); 
			return;
		}
		console.log("Apagando la Radio");
		this.estaEncendido = false;
	}

	cambiarVolumen(volumen : number) : void {
		if (this.estaEncendido) {
			this.volumenActual = volumen;
			console.log(`Volumen de la Radio ajustado a: ${this.volumenActual}`);
		} else {
			console.log("No se puede cambiar el volumen: la Radio está apagada");
		}
	}
}

