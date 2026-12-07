using System.Numerics;

public struct HurtDisplay
{
    public float date;
    public Character character;
}
public struct DamageRequest
{
    public Character soucre;//¹¥»÷Õß
    public Character target;//ÊÜ»÷Õß
    public float damage;
    public Attributs sins;
    public Attributs physical;
    public float crit;
    public bool isDot;
}
public struct DamageReust
{
    public float total;
    public float factor;
    public float crit;
}
public struct DotApplyShow
{
    public DotKind dotKind;
    public int dotIndex;
    public Character character;
}