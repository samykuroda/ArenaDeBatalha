using System;
using System.Collections.Generic;
using System.Text;

namespace ArenaBatalha
{
    internal class Guerreiro : Personagem
    {
        public Guerreiro(string nome, int vida, int ataque, int defesa ) : base(nome,vida, ataque, defesa) { }

        public override void Atacar(Personagem alvo)
        {
            int dano = CalcularDano(alvo);
            alvo.ReceberDano(dano);
            Console.WriteLine($"{Nome} ataca {alvo.Nome} e causa {dano} de dano.");
            
        }
        public override void AtaqueEspecial(Personagem alvo)
        {
            Console.WriteLine($"{Nome} usa Golpe Duplo");
            Atacar(alvo);
            if (alvo.EstaVivo) Atacar(alvo);
            ReceberDano(5);
            Console.WriteLine($"{Nome} perdeu 5 de vida pelo esforço!");
        }
    }
}
