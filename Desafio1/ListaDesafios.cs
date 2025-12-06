
namespace Desafios;

public class ListaDesafios
{

    public  void Desafio1()
    {
        Console.WriteLine("Digite seu nome: ");
        string nome = Console.ReadLine()!;

        Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!!");
    }

    public void Desafio2()
    {
        Console.WriteLine("Digite seu Primeiro Nome: ");
        string primeiroNome = Console.ReadLine()!;
        Console.WriteLine("Digite seu Sobrenome: ");
        string sobrenome = Console.ReadLine()!;

        Console.WriteLine($"Olá, {primeiroNome} {sobrenome}! Seja muito bem-vindo!!");
    }

    public void Desafio3()
    {
        double numero1 = 10.5;
        double numero2 = 4.5;
        

        double soma = numero1 + numero2;
        Console.WriteLine($"A soma de {numero1} + {numero2} é igual a {soma}");

        double subtracao = numero1 - numero2;
        Console.WriteLine($"A subtração de {numero1} - {numero2} é igual a {subtracao}");

        double multiplicacao = numero1 * numero2;
        Console.WriteLine($"A multiplicação de {numero1} * {numero2} é igual a {multiplicacao}");

        double divisao;

        if (numero2 != 0)
        {
            divisao = numero1 / numero2;
            Console.WriteLine($"A divisão de {numero1} / {numero2} é igual a {divisao}");
        }
        else
            Console.WriteLine("Divisão por zero não é permitida.");


        double media = (numero1 + numero2) / 2;
        Console.WriteLine($"A média entre {numero1} e {numero2} é igual a {media}");
    }

    public void Desafio4()
    {
        Console.WriteLine("Digite uma frase: ");
        string frase = Console.ReadLine()!;

        int qtd = frase.Replace(" ", "").Length;

        Console.WriteLine("Quantidade de caracteres na frase: " + qtd);
    }

    public void Desafio5()
    {
        while (true)
        {
            Console.WriteLine("Digite a Placa: ");
            string placa = Console.ReadLine()!;
            int qtdeCaracteres = placa.Length;

            int verificarPlaca = placa.Length / 2;

            string parteAlfa = placa.Substring(0, verificarPlaca);
            string parteNum = placa.Substring(verificarPlaca);



            if (qtdeCaracteres == 7 && parteAlfa.All(char.IsLetter) && parteNum.All(char.IsDigit))
            {
                Console.WriteLine($"{placa} - Placa Válida!\n");
            }
            else
            {
                Console.WriteLine($"{placa} - Placa Inválida!\n");
            }
        }

    }

    public void Desafio6()
    {
        DateTime dataAtual = DateTime.Now;
        Console.WriteLine("Data e hora atual: " + dataAtual.ToString("dd/MM/yyyy HH:mm:ss"));
        DateOnly somenteData = DateOnly.FromDateTime(dataAtual);
        Console.WriteLine("Apenas a data atual: " + somenteData.ToString("dd/MM/yyyy"));
        DateTime somenteHora = DateTime.UtcNow;
        Console.WriteLine("Apenas a hora atual: " + somenteHora.ToString("HH:mm:ss"));
        DateOnly somenteDataPorExtenso = DateOnly.FromDateTime(dataAtual);
        Console.WriteLine("Data por extenso: " + somenteDataPorExtenso.ToString("dd 'de' MMMM 'de' yyyy"));
    }
}
