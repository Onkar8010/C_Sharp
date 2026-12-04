namespace Delegate_Original
{
    public delegate bool predicateDelegate(int num);
    internal class Program
    {
        static void Main(string[] args)
        {
            predicateDelegate predicate = Random.IsEven;
            predicate += Random.IsOdd;
            Console.WriteLine(predicate(12));

        }
    }
}
