using UnityEngine;

public class BuildingGhost : Building
{
    public override void DestroyBuilding()
    {
        Destroy(gameObject);
    }

    public override void RotateBuilding()
    {
        transform.Rotate(Vector3.up, 90);
    }
}