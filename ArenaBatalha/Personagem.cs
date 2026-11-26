using System;
using System.Collections.Generic;
using System.Text;

namespace ArenaBatalha
{
    abstract class Personagem
    {
        public string Nome { get; set; }
        public int Ataque { get; set; }
        public int Defesa { get; set; }
        public int Vida { get; private set; }

        public bool EstaVivo => Vida > 0; // atalho para get {return Vida > 0;}

        public Personagem(string nome,int vida, int ataque, int defesa )
        {          
            if (vida < 0)
            {
                vida = 0;
            }
            this.Nome = nome;
            this.Ataque = ataque;
            this.Defesa = defesa;
            this.Vida = vida;

 
        }

        public int CalcularDano(Personagem alvo)
        {
            int dano = Ataque - alvo.Defesa;
            if (dano < 0)
            {
                dano = 1;
            }
            return dano;
        }

        public void ReceberDano(int qtdDano)
        {
            if (qtdDano > 0)
            {
                Vida -= qtdDano;
                if (Vida < 0)
                {
                    Vida = 0;
                }

            }
            
        }
        public abstract void Atacar(Personagem alvo);

        public virtual string ExibirFicha()
        {
            return $"{Nome} | Vida: {Vida} | Atk: {Ataque} | Def: {Defesa}";
        }

        public virtual void AtaqueEspecial(Personagem alvo)
        {
            int dano = Ataque * 2 - alvo.Defesa;
            if (dano < 1) dano = 1;
            Console.WriteLine($"{Nome} usa um ataque especial em {alvo.Nome} e causa {dano} de dano!");
            alvo.ReceberDano(dano);
            
        }
    }
}
