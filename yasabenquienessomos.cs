using System;

//Crea una clase llamada Héroe con un campo privado puntosVida. Luego, crea una
//Propiedad pública que permita leer la salud, pero que al intentar asignarla (set), verifique
//que el valor no sea menor a 0.

/*class Program{
        static void Main(){
        Heroe h = new Heroe();
        h.PuntosVida = 50;
        Console.WriteLine(h.PuntosVida);
        Console.ReadKey();
        }
        }
*/        
         class Heroe
        {
        private int puntosVida;
        public int PuntosVida
        {
        get {return puntosVida;}
        set {puntosVida = value < 0 ? 0 : value;}
        }
        }
    
