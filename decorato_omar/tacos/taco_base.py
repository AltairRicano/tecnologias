from taco import Taco

#Componente concreto base

class TacoBase(Taco):

    NOMBRE = ""
    PRECIO = 0.0
    CALORIAS = 0 

    def descipcion(self) -> str: 
        return self.NOMBRE

    def precio(self) -> float: 
        return self.PRECIO

    def calorias(self) -> int: 
        return self.CALORIAS

    
