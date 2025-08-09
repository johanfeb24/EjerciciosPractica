using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Variables_Impresiones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*int a = 7, b = 3, c = 1;
            Console.WriteLine("{0}{1}{2}", c,b,a);
             
            ///// RAIZ CUADRADA /////
            RaizCuadrada();*/
            ///// Convertir Grados a Radianes /////
            GradosRadianes();
            Console.ReadLine();          
        }

        ///// RAIZ CUADRADA /////        
        static void RaizCuadrada()
        {
            double raiz;
            Console.WriteLine("Ingrese un numero: ");
            int numero=int.Parse(Console.ReadLine());
            raiz= Math.Sqrt(numero);
            Console.WriteLine("La raiz cuadrada es: {0}", raiz);
        }

        ///// GRADOS - RADIANES /////
        static void GradosRadianes()
        {
            double grados, radianes;
            Console.WriteLine("Vas a convetir en grados o en radianes: g: grados o r: radianes");
            string respuesta=Console.ReadLine();
            if(respuesta == "g")
            {
                Console.WriteLine("Ingresa los grados a convertir: ");
                double gradosconvert=double.Parse(Console.ReadLine());
                radianes = gradosconvert * (Math.PI / 180);
                Console.WriteLine("La conversión de {0} grados a radianes es: {1}", gradosconvert, radianes);
            }
            else
            {
                if(respuesta == "r")
                {
                    Console.WriteLine("Ingresa los radianes a convertir: ");
                    double radianesconvert = double.Parse(Console.ReadLine());
                    grados = radianesconvert * (180/Math.PI);
                    Console.WriteLine("La conversión de {0} radianes a grados es: {1}", radianesconvert, grados);
                }
            }
        }        
    }
}
