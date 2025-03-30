using UnityEngine;

public interface IItemHandler
{
    GameObject GetItem(); // get the item from the handler
    bool AcceptItem(GameObject item); // accept the item from external source
}