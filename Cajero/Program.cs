double saldo = 1000.00;
string opcion = "";
while (opcion != "4")
{
Console.WriteLine("Elija una opción: "); 
Console.WriteLine("1. Consultar saldo");
Console.WriteLine("2. Depositar dinero");
Console.WriteLine("3. Retirar dinero");
Console.WriteLine("4. Salir");

opcion = Console.ReadLine();
switch (opcion)
{
    case "1":
        Console.WriteLine("Su saldo actual es:" + saldo);
        break;
    case "2":
        Console.WriteLine("Ingrese la cantidad a depositar: ");
        double deposito = double.Parse(Console.ReadLine());
        saldo += deposito;
        Console.WriteLine("Deposito exitoso.Su nuevo saldo es: " + saldo);
        break;
    case "3":
        Console.WriteLine("Ingrese la cantidad a retirar: ");
        double retiro = double.Parse(Console.ReadLine());
        if (retiro > saldo)
        {
            Console.WriteLine("Saldo insuficiente");
            break;
        }
        saldo -= retiro;
        Console.WriteLine("Retiro exitoso.Su nuevo saldo es: " + saldo);
        break;
    case "4":
        Console.WriteLine("Gracias por usar el cajero automatico.");
        break;
    default:
        Console.WriteLine("Opción no válida. Por favor, elija una opción del 1 al 4.");
        break;




    }

}

