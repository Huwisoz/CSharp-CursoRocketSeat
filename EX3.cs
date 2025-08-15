namespace PraticandoConceitos
{
    public class EX3
    {
        public static void Executar3()
        {
            EX3 eX3 = new EX3();

            Console.Write("Informe o primeiro numero: ");
            double primeiroNumero = double.Parse(Console.ReadLine());
            Console.Write("Informe o segundo numero: ");
            double segundoNumero = double.Parse(Console.ReadLine());

            var resultados = eX3.Operacoes(primeiroNumero, segundoNumero);
            Console.WriteLine($"\nResultados:");
            Console.WriteLine($"Soma: {resultados.soma}");
            Console.WriteLine($"Subtração: {resultados.subtração}");
            Console.WriteLine($"Multiplicação: {resultados.multiplicacao}");
            Console.WriteLine($"Divisão: {resultados.divisão}");
            Console.WriteLine($"Média: {resultados.média}");
        }

        public (double soma, double subtração, double multiplicacao, double divisão, double média) Operacoes(double primeiroNumero, double segundoNumero)
        {
           
            double soma = primeiroNumero + segundoNumero;
            double subtração = primeiroNumero - segundoNumero;
            double multiplicacao = primeiroNumero * segundoNumero;

            double divisão;
            if (segundoNumero == 0)
            {
                Console.WriteLine($"\nDivisão por 0 não é possivel!\n");
                divisão = 0;
            }
            else
            {
                divisão = primeiroNumero / segundoNumero;
            }

            double média = (primeiroNumero + segundoNumero) / 2;

            return (soma, subtração, multiplicacao, divisão, média);
        }
    }
}
