namespace H12
{
    public class Program
    {
        static void Main(string[] args)
        {
            MyBinaryTree<int> tree = new MyBinaryTree<int>();
            tree.Add(9);
            tree.Add(6);
            tree.Add(10);
            tree.Add(5);
            tree.Add(3);
            tree.Add(1);
            Console.WriteLine("Min to Max:");
            tree.PrintMinMax(); 
            Console.WriteLine("Max to Min:");
            tree.PrintMaxMin();
            Console.WriteLine("Find 6: " + tree.Find(6));
            Console.WriteLine("Find 8: " + tree.Find(8));

            Console.ReadKey();
        }
    }
}
