using System;
using System.Collections.Generic;
using System.Text;

namespace ArenaBatalha
{
    internal class Mago : Personagem
    {
        public int Mana { get; private set; }

        public Mago(string nome,int vida, int ataque, int defesa,int mana) : base(nome,vida, ataque, defesa ) 
        {
            if (mana < 0)
            {
                mana = 0;
            }
            this.Mana = mana;
        }

        public override void Atacar(Personagem alvo)
        {
            if (Mana >= 10)
            {
                int danoMagico = CalcularDano(alvo) + 10;
                alvo.ReceberDano(danoMagico);
                Mana -= 10;
                Console.WriteLine($"{Nome} ataca {alvo.Nome} e causa {danoMagico} de dano mágico.");
            }
            else
            {
                int danoNormal = CalcularDano(alvo);
                alvo.ReceberDano(danoNormal);
                Console.WriteLine($"{Nome} ataca {alvo.Nome} e causa {danoNormal} de dano normal.");
            }
        }
        public override string ExibirFicha()
        {
            
            return base.ExibirFicha() + $" | Mana: {Mana}";
        }

        public override void AtaqueEspecial(Personagem alvo)
        {
            if (Mana < 30)
            {
                Console.WriteLine("Mana insuficiente para usar Bola de Fogo! Ataque Normal!");
                Atacar(alvo);
                return;
            }
            Mana -= 30;
            int dano = Ataque * 3 - alvo.Defesa;
            if (dano < 1) dano = 1;
            Console.WriteLine($"{Nome} lança uma Bola de Fogo em {alvo.Nome} e causa {dano} de dano");
            alvo.ReceberDano(dano);
        }
    }
}
