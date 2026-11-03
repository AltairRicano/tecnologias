public class Program{
	public static void Main(){
		IComponente ram = new Producto("Memoria RAM", 80m); 
		IComponente cpu = new Producto("CPU", 220m); 
		IComponente mouse = new Producto("Mouse", 25m); 
		IComponente keyboard = new Producto("Teclado", 255m); 
		IComponente HDMI = new Producto("Cable HDMI", 30m); 

		Box pcBox = new Box("PC box"); 
		Box perifericos = new Box("Perifericos de PC"); 
		Box mainOrder = new Box("Caja principal"); 

		pcBox.Add(ram); 
		pcBox.Add(cpu); 

		perifericos.Add(mouse); 
		perifericos.Add(keyboard); 

		mainOrder.Add(pcBox); 
		mainOrder.Add(perifericos); 
		mainOrder.Add(HDMI); 

		System.Console.WriteLine("Calculo de cajas individuales"); 
		System.Console.WriteLine($"Total de pc:  {pcBox.CalcularPrecio()}");
		System.Console.WriteLine($"Total perifericos: {perifericos.CalcularPrecio()}"); 

		System.Console.WriteLine($"Calculo total: {mainOrder.CalcularPrecio()}");  
	}
}
