using UnityEngine;

public class SnowTrail : MonoBehaviour
{
    int layerIndex;
    [SerializeField] ParticleSystem snowTrail;

    private void Start()
    {
        layerIndex = LayerMask.NameToLayer("Floor");
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.layer==layerIndex)
        {
            snowTrail.Play();
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        snowTrail.Stop();
    }
}
