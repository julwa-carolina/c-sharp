
// exercicio 1 
// Controle de Pet Shop: Crie uma classe Cachorro com propriedades Nome, Raca e Idade. Crie um método Latir() que imprime "Au Au!" e um método Envelhecer() que aumenta a idade em 1 ano. 

using System;
using System.Collections.Generic;
using System.Text;

using Exercicio1;
public class Program
{
	public static void Main()
	{
		Cachorro Cao_Um = new Cachorro();
		Cao_Um.Nome = "Luna";
		Cao_Um.Raca = "Yorkshire";
		Cao_Um.Idade = 20;
		Cao_Um.ExibirDados();
		Cao_Um.Latir();
		Cao_Um.Envelhecer();
		Cao_Um.ExibirDados();
		Cao_Um.Latir();
	}
}



namespace Exercicio1
{
   public class Cachorro
   {
	   public string Nome { get; set; }
	   public string Raca { get; set; }
	   public int Idade { get; set; }
	   public void Latir() 
	   {
		   Console.WriteLine($"\nAU AU!!\n{Nome} esta latindo");
	   }
	   public void Envelhecer() 
	   {
		   Idade += 1;
		   Console.WriteLine($"{Nome} esta envelhecendo! Agora tem {Idade} anos");
	   }
	   public void ExibirDados()
	   {
		   Console.WriteLine($"Nome: {Nome} \nRaca: {Raca} \nIdade: {Idade} anos");
	   }
   }

}