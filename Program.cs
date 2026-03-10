int multiply(int numero, int multiplier)
{
    return numero * multiplier;
}

int triple(int numero)
{
    return numero * 3;
}

int doble(int numero)
{
    return numero * 2;
}
Console.WriteLine("Number You Will Multiply");

string input = Console.ReadLine();
int a=int.Parse(input);

Console.WriteLine("Number That You Will Use To Multiply");
 input = Console.ReadLine();
int b = int.Parse(input);

int resultado = multiply(a, b);

Console.WriteLine ("The Answer Is " + resultado);