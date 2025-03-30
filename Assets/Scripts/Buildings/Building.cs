public abstract class Building : AnimatedObject, IDestroyable, IRotateable
{
    public abstract void DestroyBuilding();

    public abstract void RotateBuilding();
}