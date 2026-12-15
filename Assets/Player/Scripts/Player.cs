using System.Collections;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    [Header("Objects")]
    public GameObject babyOcto;
    public bool isBabyOctoActive = false;
    public ObjectiveMenu objectiveMenu;
    public GameObject playerObject;
    public GameObject NPCOctavia;
    [SerializeField] private GameObject controlsUITutorial;

    public int chapterNum = 1;


    void Start()
    {
        if (isBabyOctoActive == false)
        {
            babyOcto.SetActive(false);
        }

        controlsUITutorial.SetActive(false);

        if (!Application.isMobilePlatform)
        {
            StartCoroutine(wait());
        }
        
    }

    IEnumerator wait()
    {
        controlsUITutorial.SetActive(true);
        yield return new WaitForSeconds(5f);
        controlsUITutorial.SetActive(false);
    }

    public void ActivateBabyOcto()
    {
        NPCOctavia.SetActive(false);
        isBabyOctoActive = true;
        babyOcto.SetActive(true);
        objectiveMenu.DeSelectDeliveries();
    }

    public void returnToStart()
    {
        this.transform.position = new Vector3(301.56f, 106.35f, 260.37f);
        print("Player returned to start position.");
    }
}
