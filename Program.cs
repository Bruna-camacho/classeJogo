using System;

class Heroi
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public string Tipo { get; set; }

    public Heroi(string nome, int idade, string tipo)
    {
        Nome = nome;
        Idade = idade;
        Tipo = tipo.ToLower();
    }

    public void Atacar()
    {
        string ataque;
        
        switch (Tipo)
        {
            case "mago":
                ataque = "magia";
                break;

            case "guerreiro":
                ataque = "espada";
                break;

            case "monge":
                ataque = "artes marciais";
                break;

            case "ninja":
                ataque = "shuriken";
                break;

            default:
                ataque = "um ataque desconhecido";
                break;
        }

        Console.WriteLine($"O {Tipo} atacou usando {ataque}!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Heroi heroi1 = new Heroi("Aiko", 25, "ninja");
        Heroi heroi2 = new Heroi("Merlin", 80, "mago");

        heroi1.Atacar();
        heroi2.Atacar();
    }
}
