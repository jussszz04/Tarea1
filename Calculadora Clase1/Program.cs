//identificacion de variable
//proceso
//salida

float num1, num2, resultado = 0;
char operador;

Console.WriteLine("digite un numero: ");
num1 = float.Parse(Console.ReadLine());
Console.WriteLine("digite un numero: ");
num2 = float.Parse(Console.ReadLine());

Console.WriteLine("Digite la operación");
operador = char.Parse(Console.ReadLine());

if (operador == '+')
{
    resultado = num1 + num2;
}
else if (operador == '-')
{
    resultado = (num1 - num2);
}
else if (operador == '*')
{
    resultado = num1 * num2;
}
else if (operador == '/')
{
    resultado = num1 / num2;
}

Console.WriteLine("Resultado: " + resultado);