using UnityEngine;
using UnityEngine.SceneManagement;  

public class CrashDetector : MonoBehaviour
{
    [SerializeField] float delayBeforeReload = 1f;
    [SerializeField] ParticleSystem crashParticles;

    private PlayerController playerController;

    void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if (other.gameObject.layer == layerIndex)
        {
            crashParticles.Play();
            playerController.DisableControls();
            Invoke("ReloadScene", delayBeforeReload);
             
        }


    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
