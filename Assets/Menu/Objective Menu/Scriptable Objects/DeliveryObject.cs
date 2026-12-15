using UnityEngine;

[CreateAssetMenu(fileName = "DeliveryObject", menuName = "Scriptable Objects/DeliveryObjects")]
public class DeliveryObject : ScriptableObject
{
    public string title;
    public string description;
    public bool completed;
}
