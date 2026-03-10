static int LerInteiro(string prompt)
{
    int valor;
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out valor) && valor >= 0)
            return valor;
        Console.WriteLine("Entrada inválida. Digite um número inteiro não negativo.");
    }
}

int horas = LerInteiro("Horas: ");
int minutos = LerInteiro("Minutos: ");
int segundos = LerInteiro("Segundos: ");

int totalMeta = horas * 3600 + minutos * 60 + segundos;

for (int i = 0; i <= totalMeta; i++)
{
    int h = i / 3600;
    int m = (i % 3600) / 60;
    int s = i % 60;

    Console.Clear();
    Console.WriteLine($"{h:D2}:{m:D2}:{s:D2}");

    if (i < totalMeta)
        Thread.Sleep(1000);
}
