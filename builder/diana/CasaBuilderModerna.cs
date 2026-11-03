public class CasaBuilderModerna : ICasaBuilder {

	private Casa _casa = new Casa(); 
	public CasaBuilderModerna ConPisos(int Pisos){
		_casa.Pisos = Pisos; 
		return this; 
	}

	public CasaBuilderModerna ConColor(string Color){
		_casa.Color = Color; 
		return this; 
	}

	public CasaBuilderModerna ConMaterial(){
		_casa.Material = "Concreto"; 
		return this; 
	}
	
	public CasaBuilderModerna ConTecho(){
		_casa.TieneTecho = true; 
		_casa.TipoTecho = "Fibrocemento"; 
		return this; 
	}
	
	public CasaBuilderModerna ConGarage(){
		_casa.TieneGarage = true; 
		return this; 
	}
	
	public CasaBuilderModerna ConJardin() {
		_casa.Jardin = true; 
		return this; 
	}
	
	public CasaBuilderModerna ConAlberca() {
		_casa.TieneAlberca = true; 
		return this; 
	}

	public casa Build(){
		Casa resultado = _casa; 
		_casa = new Casa(); 
		return resultado; 
	} 
}
