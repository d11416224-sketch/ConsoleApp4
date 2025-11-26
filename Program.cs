namespace ConsoleApp4
{
    internal class Program
    {
        static void Main()
        {
            hanoi('A', 'B', 'C');
            hanoi(from: 'A', to: 'C', aux: 'B');

        }
        static void hanoi(char from,char aux,char to)
        {
            Console.WriteLine($"{from} > {aux} > {to}");
        }
    }
}
