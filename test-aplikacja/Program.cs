// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

double CalculateAverage(int[] values)
{
    var sum = 0.0;
    foreach (var value in values)
    {
        sum += value;
    }

    return sum / values.Length;
}


int[] values = { 1, 2, 3, 4 };
Console.WriteLine(CalculateAverage(values));
