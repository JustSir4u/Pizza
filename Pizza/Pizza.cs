using System;

namespace Pizza
{
	internal class Pizza
	{
		public string Nev { get; }
		public int Meret { get; }

		public Pizza(string nev, int meret)
		{
			Nev = nev;
			Meret = meret;
		}

		public override string ToString()
		{
			return $"{Nev} ({Meret} cm)";
		}
	}
}
