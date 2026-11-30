namespace Karavani_Pod_Naem
{
    internal class Program
    {
        //1 stupka
        static void Main(string[] args)
        {
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true); //purvata karavana
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true); //vtorata karavana
            
            //2 satupka
            Console.WriteLine("Първа каравана:");
            caravan1.PrintInfo();//namirva informaciqta za caravan1
                                 //i avtomatichno q izvejda chrez PrintInfo()

            Console.WriteLine();

            Console.WriteLine("Втора каравана:");
            caravan2.PrintInfo();
        }
    }
}
