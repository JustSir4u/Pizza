using System;
using System.Threading;

namespace Pizza
{
	internal class Courier
	{
		private PizzaKemence kemence;

		public Courier(PizzaKemence kemence)
		{
			this.kemence = kemence;
		}

		public void Futtat()
		{
			while (true)
			{
				Pizza p = kemence.KiveszPizza();
				Thread.Sleep(p.Meret * 100);
				Console.WriteLine($"Futár szállította: {p}");
			}
		}
	}
}
