namespace Pizza
{
	internal class Program
	{
		static void Main(string[] args)
		{
			PizzaKemence kemence = new PizzaKemence(5);

			Chef sef1 = new Chef(kemence);
			Chef sef2 = new Chef(kemence);
			Courier futar = new Courier(kemence);

			Thread chefThread1 = new Thread(sef1.Futtat);
			Thread chefThread2 = new Thread(sef2.Futtat);
			Thread courierThread = new Thread(futar.Futtat);

			chefThread1.Start();
			chefThread2.Start();
			courierThread.Start();

			Thread.Sleep(Timeout.Infinite);
		}
	}
}
