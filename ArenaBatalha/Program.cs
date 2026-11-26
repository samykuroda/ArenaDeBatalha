namespace ArenaBatalha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Personagem personagem1 = new Personagem("Eu",10,10,10);
            Console.WriteLine(@"
▄▀█ █▀█ █▀▀ █▄░█ ▄▀█   █▀▄ █▀▀   █▄▄ ▄▀█ ▀█▀ ▄▀█ █░░ █░█ ▄▀█
█▀█ █▀▄ ██▄ █░▀█ █▀█   █▄▀ ██▄   █▄█ █▀█ ░█░ █▀█ █▄▄ █▀█ █▀█");
            Console.Write("Digite o nome do seu herói: ");
            string nome = Console.ReadLine();

            Personagem heroi = EscolherHeroi(nome);

            //Inimigos da arena
            Guerreiro goblin = new Guerreiro("Goblin", 70, 12, 4);
            Mago bruxoSombrio = new Mago("Bruxo Sombrio", 60, 18,2, 40);
            Arqueiro arqueiroFantasma = new Arqueiro("Arqueiro Fantasma", 80,13,3);

            Personagem[] inimigos = { goblin, bruxoSombrio, arqueiroFantasma };

            Console.WriteLine("\nINIMIGOS DA ARENA:");

            //Mostrar inimigos
            foreach (Personagem inimigo in inimigos)
            {
                Console.WriteLine(inimigo.ExibirFicha()); 
            }

            Personagem enemy = inimigos[Random.Shared.Next(0, inimigos.Length)];
            Console.WriteLine($"\nSeu adversário: {enemy.Nome}!");

            Batalha(heroi, enemy);
        }
    
        static Personagem EscolherHeroi(string nome)
        {
            while (true)
            {
                Console.WriteLine(@"Escolha o seu herói:
1 - Guerreiro
2 - Mago
3 - Arqueiro");
                Console.WriteLine("Digite a opção: ");
                int op = int.Parse(Console.ReadLine());

                if (op == 1) return new Guerreiro(nome, 120, 15, 8);
                if (op == 2) return new Mago(nome, 80, 20, 3, 50);
                if (op == 3) return new Arqueiro(nome, 100, 14, 5);

                Console.WriteLine("Opção Inválida! Tente Novamente: ");
            }
        }
        static void Batalha(Personagem heroi, Personagem inimigo)
        {
            int turno = 1;
            while (heroi.EstaVivo && inimigo.EstaVivo)
            {
                Console.WriteLine($"=== Turno {turno} ===");
                heroi.ExibirFicha();
                inimigo.ExibirFicha();

                string op;
                do
                {
                    Console.WriteLine("1- Atacar");
                    Console.WriteLine("2- Ataque Especial");
                    Console.Write("Opção: ");
                    op = Console.ReadLine();
                } while (op != "1" && op != "2");

                if (op == "1") heroi.Atacar(inimigo);
                else heroi.AtaqueEspecial(inimigo);

                if (inimigo.EstaVivo)
                {
                    if (Random.Shared.Next(1, 4) == 1) inimigo.AtaqueEspecial(heroi);
                    else inimigo.Atacar(heroi);
                }
                Console.WriteLine();
                turno++;
            }
            if (heroi.EstaVivo) Console.WriteLine($"VITÓRIA! {heroi.Nome} venceu {inimigo.Nome}");
            else Console.WriteLine($"Derrota... {inimigo.Nome} venceu {heroi.Nome}!");
        }
    }
    
}
