abstract class Character
{
    private string _characterType;
    protected Character(string characterType)
    {
        _characterType = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        if (_characterType == "Warrior") {
            return false;
        }
        else {
            return true;
        }
    }

    public override string ToString()
    {
        return $"Character is a {_characterType}";
    }
}

class Warrior : Character
{
    public Warrior() : base("Warrior")
    {
    }

    public override int DamagePoints(Character target)
    {
        if (target.Vulnerable() == true){
            return 10;
        }else {
            return 6;
        }
    }
}

class Wizard : Character
{
    private bool _spellIsPrepared = false;
    
    public Wizard() : base("Wizard")
    {
    }

    public override int DamagePoints(Character target)
    {
        if (_spellIsPrepared == true) {
            return 12;
        }else {
            return 3;
        }
    }

    public override bool Vulnerable(){
        if (_spellIsPrepared == false){
            return true;
        }else {
            return false;
        }
    }

    public void PrepareSpell()
    {
        _spellIsPrepared = true;
    }
}
