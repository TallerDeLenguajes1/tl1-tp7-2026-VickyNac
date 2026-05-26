using Herramientas;

// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");
Calculadora Calculadora1=new Calculadora();// creo una instancia, un objeto llamado calculadora1


//int Valor1;
//int Valor2;

Console.WriteLine("###### CALCULADORA ###### \n");
Console.WriteLine("Ingrese el primer numero: ");
int Valor1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese el primer numero: ");
int Valor2 = Convert.ToInt32(Console.ReadLine());
//Calculadora Calculadora1=new Calculadora(Valor1, Valor2);// creo una instancia, un objeto llamado calculadora1

Sumar(Valor1, Valor2);

Console.WriteLine(Calculadora1.Resultado);