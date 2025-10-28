//Tamrin01.MohammadparsaAkkaf

Console.WriteLine("Enter the number");

do
{
    string input = Console.ReadLine();
    int n = int.Parse(input);
    bool x = true;

    for (int k = n - 1; k > 1; k--)
    {
        if (n % k == 0)
        {
            x = false;
            break;
        }
    }

    if (x == true)
    {
        Console.WriteLine("Aval");
    }
    else
    {
        Console.WriteLine("Morakab");
    }

    Console.WriteLine("........................");
    Console.WriteLine("Now enter another number");
}
while (true);