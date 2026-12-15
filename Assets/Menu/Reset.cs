using UnityEngine;
using Unity.Collections;
using UnityEngine.SceneManagement;
using System.Collections;

public class Reset : MonoBehaviour
{
    [Header("Delivery Data")]
    public DeliveryObject Letters;
    public DeliveryObject Quills;
    public DeliveryObject Potions;

    public DeliveryObject Trotters;
    public DeliveryObject Fabric;
    public DeliveryObject Mushrooms;

    public DeliveryObject Carrot;
    public DeliveryObject Ink;
    public DeliveryObject Flowers;

    [Header("Player & Others")]
    public PlayerMovement player;
    public ObjectiveMenu objectiveMenu;
    public GameObject thankYouMessage;
    public GameObject playerObject;

    private void Start()
    {
        thankYouMessage.SetActive(false);
    }

    public void ResetGame()
    {
        Letters.completed = false;
        Quills.completed = false;
        Potions.completed = false;
        Trotters.completed = false;
        Fabric.completed = false;
        Mushrooms.completed = false;
        Carrot.completed = false;
        Ink.completed = false;
        Flowers.completed = false;

        StartCoroutine(thankYou());
    }

    IEnumerator thankYou()
    {
        thankYouMessage.SetActive(true);
        playerObject.GetComponent<PlayerController>().canMove = false;
        yield return new WaitForSeconds(4);
        thankYouMessage.SetActive(false);
        playerObject.GetComponent<PlayerController>().canMove = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
