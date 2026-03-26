namespace classtask2;

public class Archer :Character
{
    public override void Attack(Character target)
    {
        int damage = Damage;

        for(int i=1; i<=100; i++)
        {
            if(i == 30)
            {
                Damage = Damage * 2;
            }
        }
        target.Defend(Damage);


    }

}
