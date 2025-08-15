using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraticandoConceitos
{
    public class EX6
    {
        public static void Executar6()
        {
            Console.WriteLine("\n--------FORMATOS DE DATA--------");
            DateTime data = DateTime.UtcNow;
            string dataCompleta = data.ToString("dddd, dd 'de' MMMM 'de' yyyy, 'as' HH:mm:ss ");
            string dataSoNumeros = data.ToString("dd/MM/yyyy");
            string dataHoras = data.ToString("HH:mm");
            string dataMesExtenso = data.ToString("dd 'de' MMMM 'de' yyyy");
            Console.WriteLine($"Data normal: {dataCompleta}");
            Console.WriteLine($"Data só números: {dataSoNumeros}");
            Console.WriteLine($"Data e horas: {dataHoras}");
            Console.WriteLine($"Mês por extenso: {dataMesExtenso}");
        }
    }
}
