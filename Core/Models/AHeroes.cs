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
        
    }
}
