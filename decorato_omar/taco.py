from abc import ABC, abstractmethod

class Taco(ABC): 
    #Componente

    @abstractmethod 
    def descricion(self) -> str: 
        pass 

    @abstractmethod 
    def precio(self) -> float: 
        pass 

    @abstractmethod
    def calorias(self) -> int: 
        pass 

        
