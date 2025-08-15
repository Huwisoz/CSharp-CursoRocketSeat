namespace PraticandoConceitos
{
    class Program
    {
        static void Main()
        {
            bool continuar = true;

            while(continuar == true)
            {
                Console.WriteLine("\nInforme uma opção de execução\n" +
                    "1 - Exercicio 1\n" +
                    "2 - Exercicio 2\n" +
                    "3 - Exercicio 3\n" +
                    "4 - Exercicio 4\n" +
                    "5 - Exercicio 5\n" +
                    "6 - Exercicio 6\n" +
                    "0 - sair" +
                    "Opção: ");

                int opcao = int.Parse(Console.ReadLine());

                switch (opcao) {
                    case 1:
                        EX1.Executar1();
                        break;
                    case 2:
                        EX2.Executar2();
                        break;
                    case 3:
                        EX3.Executar3();
                        break;
                    case 4:
                        EX4.Executar4();
                        break;
                    case 5:
                        EX5.Executar5();
                        break;
                    case 6:
                        EX6.Executar6();
                        break;
                    case 0:
                        continuar = false;
                        break;
                }
            }
        }
    }
}
