from taco import Taco

class ExtraTaco(Taco): 

    def __init__(self, taco: Taco): 
        self._taco = taco

    def descripcion(self) -> str: 
        return self._taco.descripcion()
        
    def precio(self) -> float: 
        return self._taco.precio()

    def calorias(self) -> int: 
        reutn self._taco.calorias()
        
