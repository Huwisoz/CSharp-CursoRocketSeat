using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraticandoConceitos
{
    public class EX4
    {
        public static void Executar4()
        {
            Console.Write("Informe uma palavra: ");
            string palavra = Console.ReadLine();
            string palavraSemEspacos = palavra.Replace(" ", "");

            int qtdCaracteres = palavraSemEspacos.Length;
            Console.WriteLine($"A palavra: {palavra} possui {qtdCaracteres} caracteres");
        }

    }
}
