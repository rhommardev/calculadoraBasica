
       //calculadora basica 

        Console.WriteLine("Calculadora Básica");
        Console.WriteLine("Seleccione una operación:");
        Console.WriteLine("1. Sumar");
        Console.WriteLine("2. Restar");
        Console.WriteLine("3. Multiplicar");
        Console.WriteLine("4. Dividir");

      // Leer la opción del usuario
        string opcion = Console.ReadLine();
        Console.WriteLine("Ingrese el primer número:");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese el segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());
        double resultado = 0;
   
       // Realizar la operación seleccionada
        switch (opcion)
        {
            case "1":
                resultado = num1 + num2;
                break;
            case "2":
                resultado = num1 - num2;
                break;
            case "3":
                resultado = num1 * num2;
                break;
            case "4":
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Error: División por cero no permitida.");
                    return;
                }
                break;
            default:
                Console.WriteLine("Opción no válida.");
                return;
        }
        Console.WriteLine($"El resultado es: {resultado}");


