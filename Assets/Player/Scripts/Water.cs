using UnityEngine;

public class Water : MonoBehaviour
{
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc)
            {
                cc.enabled = false;
                other.transform.position = new Vector3(301.56f, 106.35f, 260.37f);
                cc.enabled = true;
            }
        }
    }
}
