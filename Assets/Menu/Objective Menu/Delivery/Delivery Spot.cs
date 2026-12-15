using UnityEngine;

public class DeliverySpot : MonoBehaviour
{
    [SerializeField] private GameObject self;
    [SerializeField] private DeliveryObject targetObject;
    [SerializeField] private GameObject VFXs;
    [SerializeField] private GameObject DropOffPopUp;
    public ObjectiveMenu objectiveMenu;
    public int chaptDeliveryNumber;


    private void Start()
    {
        VFXs.SetActive(false);
        DropOffPopUp.SetActive(false);
    }

    public void OnTriggerEnter(UnityEngine.Collider other)
    {
        if (chaptDeliveryNumber == objectiveMenu.currentChapterNumber)
        {
            VFXs.SetActive(true);
            DropOffPopUp.SetActive(true);
        }
    }

    public void OnTriggerExit(UnityEngine.Collider other)
    {
        VFXs.SetActive(false);
        DropOffPopUp.SetActive(false);
    }


    public void ItemDelivered()
    {
        targetObject.completed = true;
        objectiveMenu.CheckDeliveries();
        DropOffPopUp.SetActive(false);
        Destroy(self);
    }
}
