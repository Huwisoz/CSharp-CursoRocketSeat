namespace PraticandoConceitos
{
    public class EX1
    {
        public static void Executar1()
        {

            Console.Write("Informe seu nome: ");
            string? nome = Console.ReadLine();

            string? mensagem = Console.ReadLine();
            Console.WriteLine($"\nOlá, {nome}! Seja muito bem-vindo!");
        }
    }
}
