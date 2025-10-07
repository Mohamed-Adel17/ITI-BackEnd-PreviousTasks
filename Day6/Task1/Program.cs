using Task1;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (MyList<int> list = new MyList<int>())
            {
                try
                {
                    list.Add(1);
                    list.Add(4);
                    list.Add(15);
                    list.Add(8);
                    list.Add(9);
                    list.Add(50);
                    list[10] = 3; //throws an exception
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError : {ex}\n");
                }
                
                list.Print();
            }
        }
    }
}




