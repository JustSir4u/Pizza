using System;
using System.Threading;

namespace Pizza
{
	internal class Chef
	{
		private PizzaKemence kemence;
		private static Random r = new Random();
		private static string[] nevek = { "Margherita", "Sonkás", "Hawaii", "Vegetáriánus", "4 Sajt" };

		public Chef(PizzaKemence kemence)
		{
			this.kemence = kemence;
		}

		public void Futtat()
		{
			while (true)
			{
				Thread.Sleep(r.Next(2000, 3001));
				string nev = nevek[r.Next(0, nevek.Length)];
				int meret = r.Next(20, 41);
				Pizza p = new Pizza(nev, meret);
				kemence.FeladPizza(p);
				Console.WriteLine($"Séf készítette: {p}");
			}
		}
	}
}
