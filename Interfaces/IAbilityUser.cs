using System;

namespace HeroEngine.Interfaces
{
    public interface IAbilityUser
    {
        IReadOnlyList<IAbility> Abilities { get; }

        void AddAbility(IAbility ability);
        void UseAbility(IAbility ability);
    }
}
