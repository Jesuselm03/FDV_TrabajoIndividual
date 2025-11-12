using UnityEngine;

public class ControlBandido : MonoBehaviour
{
    private Animator miAnimator;

    void Start()
    {
        miAnimator = GetComponent<Animator>();
    }

    public void Morir()
    {
        if (miAnimator != null)
        {
            miAnimator.SetTrigger("Muerte");
        }
        
        GetComponent<Collider2D>().enabled = false;
        
        this.enabled = false;
        
        Destroy(gameObject, 1f);
    }
}