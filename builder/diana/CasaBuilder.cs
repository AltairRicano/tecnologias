public class CasaBuilder : ICasaBuilder {

	private Casa _casa = new Casa(); 
	public CasaBuilder ConPisos(int Pisos){
		_casa.Pisos = Pisos; 
		return this; 
	}

	public CasaBuilder ConColor(string Color){
		_casa.Color = Color; 
		return this; 
	}

	public CasaBuilder ConMaterial(){
		_casa.Material = "Madera"; 
		return this; 
	}
	
	public CasaBuilder ConTecho(){
		_casa.TieneTecho = true; 
		_casa.TipoTecho = "Lamina"; 
		return this; 
	}
	
	public CasaBuilder ConGarage(){
		_casa.TieneGarage = true; 
		return this; 
	}
	
	public CasaBuilder ConJardin() {
		_casa.Jardin = true; 
		return this; 
	}
	
	public CasaBuilder ConAlberca() {
		_casa.TieneAlberca = true; 
		return this; 
	}

	public casa Build(){
		Casa resultado = _casa; 
		_casa = new Casa(); 
		return resultado; 
	} 
}
