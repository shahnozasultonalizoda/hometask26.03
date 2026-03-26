namespace classtask2;

public abstract class Character
{
    public string Name {get; set;}="";
    public int Health {get; set;}
    public int Damage {get; set;}

    public virtual void Attack(Character target){}

    public virtual void Defend(int damage)
    {
        Health = Health - damage;
    }

    public bool IsAlive()
    {
        if(Health > 0)
        {
            return true;
        }

        else return false;
        
    }
    

}
