namespace classtask2;

public class Mage :Character
{
    public override  void Attack(Character target)
    {
        Damage = target.Damage;
    }

    public override void Defend(int damage)
    {
       Health = Health - damage/2;
    }


}
