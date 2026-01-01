using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float delayBeforeReload = 1f;
    [SerializeField] ParticleSystem finishParticles;

    UI_Manager uiManager;

    void Start()
    {
        uiManager=FindAnyObjectByType<UI_Manager>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        // can compare it through layers :
        
        int layerIndex =LayerMask.NameToLayer("Player"); //it stores the index of the layer named "Player"

        if (other.gameObject.layer == layerIndex) //gameObject.layer returns the layer index of the game object
        {
            finishParticles.Play();
            uiManager.AddScore(500);
            Invoke("ReloadScene", delayBeforeReload);
            
        }
        
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
