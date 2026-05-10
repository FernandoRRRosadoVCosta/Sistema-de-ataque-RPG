using System;

class Personagem
{
    public int Vida;
    public int Ataque;

    public Personagem(int vida, int ataque)
    {
        Vida = vida;
        Ataque = ataque;
    }

    public void SofrerDano(int dano)
    {
        Vida -= dano;
        if (Vida < 0)
            Vida = 0;
    }
}

class Jogo
{
    static void Main()
    {
        Personagem jogador = new Personagem(100, 20);
        Personagem inimigo = new Personagem(80, 15);

        Random random = new Random();

        Console.WriteLine("  Combate iniciado!\n");

        while (jogador.Vida > 0 && inimigo.Vida > 0)
        {
            Console.WriteLine($" Jogador: {jogador.Vida} HP");
            Console.WriteLine($" Inimigo: {inimigo.Vida} HP\n");

            Console.WriteLine("Escolha uma ação:");
            Console.WriteLine("1 - Atacar");
            Console.WriteLine("2 - Defender");
            Console.WriteLine("3 - Curar");
            Console.Write("Opção: ");

            string escolha = Console.ReadLine();
            Console.WriteLine();

            // Turno do jogador
            if (escolha == "1")
            {
                int dano = jogador.Ataque + random.Next(-5, 6);
                inimigo.SofrerDano(dano);
                Console.WriteLine($" Você causou {dano} de dano!");
            }
            else if (escolha == "2")
            {
                Console.WriteLine(" Você se preparou para defender!");
            }
            else if (escolha == "3")
            {
                int cura = random.Next(10, 21);
                jogador.Vida += cura;
                Console.WriteLine($" Você se curou em {cura} HP!");
            }
            else
            {
                Console.WriteLine("Ação inválida!");
                continue;
            }

            // Turno do inimigo
            int acaoInimigo = random.Next(1, 3);

            if (acaoInimigo == 1)
            {
                int danoInimigo = inimigo.Ataque + random.Next(-3, 4);
                jogador.SofrerDano(danoInimigo);
                Console.WriteLine($" O inimigo atacou e causou {danoInimigo} de dano!");
            }
            else
            {
                Console.WriteLine(" O inimigo hesitou...");
            }

            Console.WriteLine("\n------------------------\n");
        }

        if (jogador.Vida > 0)
            Console.WriteLine(" Você venceu o combate!");
        else
            Console.WriteLine("Você foi derrotado...");
    }
}
