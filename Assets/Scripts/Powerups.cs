using UnityEditor.U2D.Aseprite;
using UnityEngine;

public class Powerups : MonoBehaviour
{
    [SerializeField] PowerUpSO powerUp;
    [SerializeField] ParticleSystem powerParticle;
    int layerIndex;
    PlayerController playerController;
    SpriteRenderer spriteRenderer;
    float timeLeft;
   

    void Start()
    {
        
        layerIndex = LayerMask.NameToLayer("Player");
        playerController = FindAnyObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timeLeft = powerUp.GetTime();
    }
    void Update()
    {

        CountDownTimer();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == layerIndex && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;
            //Activate powerup
            playerController.ActivatePowerup(powerUp);
            powerParticle.Play();



        }
    }

    void CountDownTimer()
    {
        if (spriteRenderer.enabled == false)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                if (timeLeft <= 0)
                {
                    playerController.DeActivatePowerup(powerUp);
                    powerParticle.Stop();

                }

            }

        }
    }
}

