namespace PraticandoConceitos
{
    public class EX2
    {
        public static void Executar2()
        {
            Console.Write("Informe seu nome: ");
            string? nome = Console.ReadLine();
            Console.Write("Informe seu sobrenome: ");
            string? sobrenome = Console.ReadLine();
            Console.WriteLine($"\nOlá, {nome} {sobrenome}");
        }


    }
}
