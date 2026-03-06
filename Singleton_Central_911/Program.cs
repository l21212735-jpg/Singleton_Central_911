using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton_Central_911
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Central_911 Llamada1 = Central_911.Obtener_Instancia();
            Central_911 Llamada2 = Central_911.Obtener_Instancia();
            Central_911 Llamada3 = Central_911.Obtener_Instancia();

            Operador op1 = new Operador(1, "Gustavo");
            Operador op2 = new Operador(2, "Ana");
            Operador op3 = new Operador(3, "Hermenegildo");

            Llamada1.ConectarLlamada(op1, "Incendio");
            Llamada2.ConectarLlamada(op2, "Violeta");
            Llamada3.ConectarLlamada(op3, "Allanamiento de morada");
            Llamada1.ConectarLlamada(op1, "Accidente");
            Llamada2.ConectarLlamada(op2, "Intento de suicidio");
            Llamada3.ConectarLlamada(op3, "Infarto");

            Console.WriteLine("\n ReferenceEquals_1_2: " + ReferenceEquals(Llamada1, Llamada2));
            Console.WriteLine("\n ReferenceEquals_1_3: " + ReferenceEquals(Llamada1, Llamada3));

            Console.ReadKey();
        }
    }
}
