using System;
using System.Collections.Generic;
using System.Text;

namespace ArenaBatalha
{
    internal class Arqueiro : Personagem
    {
        public Arqueiro(string nome,int vida, int ataque, int defesa) : base(nome, vida, ataque, defesa) { }
        public override void Atacar(Personagem alvo)
        {
            int critico = Random.Shared.Next(1, 101);

            if (critico > 25) {            
            int dano = CalcularDano(alvo);
            alvo.ReceberDano(dano);
            Console.WriteLine($"{Nome} ataca {alvo.Nome} e causa {dano} de dano."); }
            else
            {
                int danoCritico = CalcularDano(alvo) * 2;
                alvo.ReceberDano(danoCritico);
                Console.WriteLine($"{Nome} ataca {alvo.Nome} e causa {danoCritico} de dano crítico.");
            }

        }
    }
}
