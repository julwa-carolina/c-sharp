// exercicio 3
// Lâmpada Inteligente: Crie uma classe Lampada com uma propriedade booleana Ligada. Crie métodos Ligar(), Desligar() e Status() (que diz se ela está acesa ou apagada) 

using System;
using System.Collections.Generic;
using System.Text;

using Exercicio2;
internal class Program1 
{
	internal static void Main()
	{
		Lampada led = new Lampada();
		led.Ligada = true;
		led.Status();
		led.Desligar();
		led.Status();
	}
}

namespace Exercicio2 
{
	public class Lampada 
	{
		public bool Ligada { get; set; }
		public void Ligar()
		{
			if (Ligada == false) 
			{
				Console.WriteLine($"Ligando a lampada...");
				Ligada = true;
			} 
			else 
			{
				Console.WriteLine($"A lampada ja esta ligada");
			}
		}
		
		public void Desligar()
		{
			if (Ligada == true) 
			{
				Console.WriteLine($"Desligando a lampada");
				Ligada = false;
			}
			else
			{
				Console.WriteLine($"A lampada ja esta desligada");
			}
		}
		
		public void Status()
        {
            if(Ligada == false)
            {
                Console.WriteLine($"Status: Lâmpada desligada");
            } else
            {
                Console.WriteLine($"Status: Lâmpada ligada");
            }
        }
	}
}