import type { Dispositivo } from "./Dispositivo.ts";

export class Tv implements Dispositivo {
	private estaEncendido = false; 
	private volumenActual = 10;

	encender() : void{
		if( this.estaEncendido ) {
			console.log("La tele ya está encendida"); 
			return;
		}
		console.log("Encendiendo la TV");
		this.estaEncendido = true;
	}

	apagar() : void{
		if( !this.estaEncendido ) {
			console.log("La tele ya está apagada"); 
			return;
		}
		console.log("Apagando la TV");
		this.estaEncendido = false;
	}

	cambiarVolumen(volumen : number) : void {
		if (this.estaEncendido) {
			this.volumenActual = volumen;
			console.log(`Volumen de la TV ajustado a: ${this.volumenActual}`);
		} else {
			console.log("No se puede cambiar el volumen: la TV está apagada");
		}
	}
}

