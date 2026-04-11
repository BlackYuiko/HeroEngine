using System;

namespace HeroEngine.Core.Models
{
    public abstract class AHeroes
    {
        public string Name { get; protected set; }
        protected int Level { get; set; }
        protected int MaxHP { get; set; }
        protected int DmgAttack { get; set; }
        public int CurrentHP { get; protected set; }

        protected AHeroes(string name, int level)
        {
            Name = name;
            Level = level;
        }

        public abstract void Presentation();
        
        public abstract void Attack();
        
        public abstract void ReceiveDamage(int dmgReceived);

        public virtual void Heal(int amount)
        {
            CurrentHP += amount;
            if (CurrentHP > MaxHP) CurrentHP = MaxHP;

            Console.WriteLine($"{Name} heals {amount} HP! HP: {CurrentHP}/{MaxHP}");
        }

        public virtual void Support(string msgSupport)
        {
            Console.WriteLine($"{Name} support all the team with a message: {msgSupport}");
        }

    }
}
