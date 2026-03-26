namespace classtask2;

public class Warrior : Character
{
   public override void Attack(Character target)
    {
        Damage = target.Damage;
    }

    public override void Defend(int damage)
    {
        base.Defend(damage);
    }

}
