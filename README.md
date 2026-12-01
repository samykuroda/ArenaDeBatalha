# ⚔️ Arena de Batalha

Jogo de batalha por turnos no console, feito em **C#** como projeto de estudo de Programação Orientada a Objetos.

Escolha o nome e a classe do seu herói e enfrente um adversário sorteado da arena. Use ataques normais ou especiais para vencer!

```
▄▀█ █▀█ █▀▀ █▄░█ ▄▀█   █▀▄ █▀▀   █▄▄ ▄▀█ ▀█▀ ▄▀█ █░░ █░█ ▄▀█
█▀█ █▀▄ ██▄ █░▀█ █▀█   █▄▀ ██▄   █▄█ █▀█ ░█░ █▀█ █▄▄ █▀█ █▀█
```

## 🎮 Como funciona

1. Digite o nome do seu herói.
2. Escolha sua classe: **Guerreiro**, **Mago** ou **Arqueiro**.
3. Um inimigo é sorteado entre os adversários da arena.
4. A cada turno, você escolhe entre **Atacar** ou usar o **Ataque Especial**.
5. O inimigo reage: há 1/3 de chance de ele usar o ataque especial.
6. A batalha termina quando um dos lutadores fica sem vida.

## 🧙 Personagens

### Heróis

| Classe    | Vida | Ataque | Defesa | Mana |
|-----------|:----:|:------:|:------:|:----:|
| Guerreiro | 120  | 15     | 8      | —    |
| Mago      | 80   | 20     | 3      | 50   |
| Arqueiro  | 100  | 14     | 5      | —    |

### Inimigos da arena

| Inimigo           | Classe    | Vida | Ataque | Defesa | Mana |
|-------------------|-----------|:----:|:------:|:------:|:----:|
| Goblin            | Guerreiro | 70   | 12     | 4      | —    |
| Bruxo Sombrio     | Mago      | 60   | 18     | 2      | 40   |
| Arqueiro Fantasma | Arqueiro  | 80   | 13     | 3      | —    |

## 🧠 Conceitos praticados

- **Herança**: `Guerreiro`, `Mago` e `Arqueiro` herdam de `Personagem`
- **Polimorfismo**: cada classe tem seu próprio `Atacar` e `AtaqueEspecial`
- **Laços e condicionais** para controlar os turnos da batalha
- **Aleatoriedade** com `Random.Shared` (sorteio do inimigo e do ataque especial)
- **Entrada e saída no console**, com validação das opções

## 🚀 Como executar

Pré-requisito: [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
# Clone o repositório
git clone https://github.com/samykuroda/ArenaDeBatalha.git

# Entre na pasta do projeto
cd ArenaDeBatalha

# Execute
dotnet run
```


## 👩‍💻 Autora

Feito por **Samy Kuroda** como projeto de estudo.

[GitHub](https://github.com/samykuroda)
