using UnityEngine;
using System.Collections;

public class Touchscreen : MonoBehaviour
{
    [SerializeField] private GameObject touchScreenTutorial;

    private void Start()
    {
        gameObject.SetActive(Application.isMobilePlatform);
        touchScreenTutorial.SetActive(Application.isMobilePlatform);
        if (Application.isMobilePlatform)
        {
            StartCoroutine(PopUpTimer());
        }
    }


    IEnumerator PopUpTimer()
    {
        yield return new WaitForSeconds(3);
        touchScreenTutorial.SetActive(false);
    }
}
