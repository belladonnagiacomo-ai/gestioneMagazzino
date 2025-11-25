namespace gestioneMagazzino
{
    internal class Program
    {
        static void Prodotti(int num)
        {
            string[] prodotti = new string[num];
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine("dammi il " + (i + 1) + " prodotto");
                string nome = Console.ReadLine();
                prodotti[i] = nome;

            }

            int[] Quantità = new int[num];
            for(int i = 0;i < num; i++)
            {
                Console.WriteLine("dimmi la quantita di " + prodotti[i]);
                int q = Convert.ToInt32 (Console.ReadLine());
                Quantità [i] = q;
            }

            double[] prezzo = new double[num];
            for (int i = 0;i < num ; i++)
            {
                Console.WriteLine("dimmi il prezzo di " + prodotti[i]);
                double p = Convert.ToDouble (Console.ReadLine());
                prezzo[i] = p;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("dimmi quanti prodotti vuoi");
            int num = Convert.ToInt32(Console.ReadLine());
            Prodotti(num);
           
            
           
        }
    }
}
