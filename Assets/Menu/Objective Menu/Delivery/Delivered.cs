using UnityEngine;

public class Delivered : MonoBehaviour
{
    public DeliverySpot selfDeliverySpot;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            selfDeliverySpot.ItemDelivered();
        }
    }
}