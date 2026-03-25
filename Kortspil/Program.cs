namespace Kortspil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cards[] kort = new Cards[52];
            Card[] type = (Card[])Enum.GetValues(typeof(Card));
            Value[] Tal = (Value[])Enum.GetValues(typeof(Value));


            int counter = 0;

            for (int i = 0; i< type.Length; i++)
             {
                for (int j = 0; j <Tal.Length; j++)
                {
                    kort[counter] = new Cards(Tal[j], type[i]);

                    counter++;
                }



             }


            foreach (Cards resultat in kort)
            {

                Console.WriteLine(resultat.ToString()) ;

            }
            
        }
    }
}
