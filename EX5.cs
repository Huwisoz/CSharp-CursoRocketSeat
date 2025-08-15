using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PraticandoConceitos
{
    public class EX5
    {
        public static bool Executar5()
        {

            Console.Write("Digite a placa do veículo: ");
            string placa = Console.ReadLine().Trim().ToUpper();

            bool placaValida = ValidarPlaca(placa);

            if (placaValida)
            {
                Console.WriteLine("Placa do veiculo é valida");
                return true;
            }
            else
            {
                Console.WriteLine("Placa do veiculo é invalida");
                return false;
            }
        }

        static bool ValidarPlaca(string placa)
        {
            if (placa.Length != 7)
                return false;

            for (int i = 0; i < 3; i++)
            {
                if (!char.IsLetter(placa[i]))
                    return false;
            }

            for (int i = 3; i < 7; i++)
            {
                if (!char.IsDigit(placa[i]))
                    return false;
            }

            return true;
        }

    }
}
