using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    InputAction moveAction;
    Rigidbody2D rb2D;
    SurfaceEffector2D surfaceEffector2D;

    [SerializeField] UI_Manager uiManager;

    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float baseSpeed = 5f;
    [SerializeField] float boostSpeed = 15f;

    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] TextMeshProUGUI torqueText;

    Vector2 moveVector;
    public bool canControlPlayer = true;
    float previousRotation;
    float CurrentRotation;
    float TotalRotation;
    int flipCount;
    bool isGrounded;


    void Start()
    {
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        rb2D = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        if (canControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();
            CalculateFlips();
        }



    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.collider.CompareTag("Floor"))
        {
            isGrounded = false;
        }
    }

    public void DisableControls()
    {
        canControlPlayer = false;
    }

    private void RotatePlayer()
    {

        moveVector = moveAction.ReadValue<Vector2>();

        if (!isGrounded)
        {
            if (moveVector.x < 0)
            {
                rb2D.AddTorque(torqueAmount);
            }
            else if (moveVector.x > 0)
            {
                rb2D.AddTorque(-torqueAmount);
            }
        }

    }

    private void BoostPlayer()
    {
        if (moveVector.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    private void CalculateFlips()
    {
        CurrentRotation = transform.rotation.eulerAngles.z;
        TotalRotation += Mathf.DeltaAngle(previousRotation, CurrentRotation);
        int randomScore = Random.Range(25, 51);

        if (TotalRotation > 340f || TotalRotation < -340f)
        {
            flipCount++;
            TotalRotation = 0f;
            uiManager.AddScore(randomScore);
        }

        previousRotation = CurrentRotation;
    }

    public void ActivatePowerup(PowerUpSO powerup)
    {
        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed += powerup.GetValueChange();
            boostSpeed += powerup.GetValueChange();
            speedText.gameObject.SetActive(true);

        }
        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount += powerup.GetValueChange();
            torqueText.gameObject.SetActive(true);

        }

    }
    public void DeActivatePowerup(PowerUpSO powerup)
    {
        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed -= powerup.GetValueChange();
            boostSpeed -= powerup.GetValueChange();
            speedText.gameObject.SetActive(false);

        }
        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount -= powerup.GetValueChange();
            torqueText.gameObject.SetActive(false);
        }
    }
}
