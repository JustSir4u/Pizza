using System;

namespace Pizza
{
	internal class PizzaKemence
	{
		private SzinkronPuffer<Pizza> puffer;

		public PizzaKemence(int maxMeret)
		{
			puffer = new SzinkronPuffer<Pizza>(maxMeret);
		}

		public void FeladPizza(Pizza p)
		{
			puffer.Hozzaad(p);
		}

		public Pizza KiveszPizza()
		{
			return puffer.Kivesz();
		}
	}
}
