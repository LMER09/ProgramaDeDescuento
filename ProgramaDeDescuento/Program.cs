using System;

namespace ProgramaDeDescuento
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cual es el monto de la compra?");
            Double monto = double.Parse(Console.ReadLine());

            Console.WriteLine("Que tipo de cliente es? (1= Regular, 2= VIP)");
            int tipo = int.Parse(Console.ReadLine());

            double descuento = 0;

            if (tipo == 1)
            {
                if (monto >= 5000)
                    descuento = monto * 0.05;

            }
            else
            {
                if (tipo == 2)
                {
                    if (monto >= 5000)
                        descuento = monto * 0.10;
                    else
                        descuento = monto * 0.07;
                }
            }

            double total = monto - descuento;

            Console.WriteLine($"El descuento es : {descuento:F2}");
            Console.WriteLine($"El total a pagar es:  {total:F2}");

            Console.ReadKey();
        }
    }
}