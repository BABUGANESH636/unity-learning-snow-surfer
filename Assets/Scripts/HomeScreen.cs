using UnityEngine;
using System.Collections;
using TMPro;    

public class HomeScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI tapToBeginText;
    private void Start()
    {
        StartCoroutine(TapToBegin());
    }
    
    IEnumerator TapToBegin()
    {
        while (true)
        {
            tapToBeginText.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);

            tapToBeginText.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
        }
        
    }
}
