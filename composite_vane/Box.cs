using System.Collections.Generic;
using System.Linq;

public class Box : IComponente {
	private readonly List<IComponente> _children = new(); 
	public string Name { get; }

	public Box(string name) => Name = name; 

	public void Add(IComponente componente) => _children.Add(componente);  
	public void Remove(IComponente componente) => _children.Remove(componente); 

	public decimal CalcularPrecio() => _children.Sum(child => child.CalcularPrecio()); 

	public void Display(int indent = 0) {
		System.Console.WriteLine(new string('=', indent) + $" + [CAJA] {Name}"); 
		foreach (var child in _children) {
			child.Display(indent + 2); 
		}
	}
}
