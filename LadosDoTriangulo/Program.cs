using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LadosDoTriangulo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int ladoX, ladoY, ladoZ;
            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("Descubra qual o tipo do triangulo");

                Console.Write("Qual a medida do lado X: ");
                ladoX = int.Parse(Console.ReadLine());

                Console.Write("Qual a medida do lado Y: ");
                ladoY = int.Parse(Console.ReadLine());

                Console.Write("Qual a medida do lado Z: ");
                ladoZ = int.Parse(Console.ReadLine());

                int somaDoisLados1 = ladoX + ladoY;
                int somaDoisLados2 = ladoX + ladoZ;


                if (somaDoisLados1 >= ladoZ && somaDoisLados2 >= ladoY)
                {
                    if (ladoX == ladoY && ladoY == ladoZ)
                    {
                        Console.WriteLine("Este é um triangulo equilátero!");
                    }
                    else if (ladoX == ladoY && ladoY != ladoZ || ladoY == ladoZ && ladoZ != ladoX || ladoX == ladoZ && ladoZ != ladoY)
                    {
                        Console.WriteLine("Este é um triangulo isósceles");

                    }
                    else if (ladoX != ladoY && ladoY != ladoZ)
                    {
                        Console.WriteLine("Este é um triangulo escaleno");
                    }
                }
                else
                {
                    Console.WriteLine("Para saber qual triangulo é a soma de quaisquer dois lados deve ser maior que o terceiro lado.");
                                        
                }

                Console.WriteLine("-----------------");

                Console.Write("Para continuar digite 1 para finalizar digite 2: ");
                int teste = int.Parse(Console.ReadLine());

                if(teste == 1)
                {
                    continuar = true;
                    Console.Clear();
                }
                else
                {
                    continuar = false;
                }
                    
            }
        }
    }
}
