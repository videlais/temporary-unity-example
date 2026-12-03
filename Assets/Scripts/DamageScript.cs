using UnityEngine;

public class DamageScript : MonoBehaviour
{
    [SerializeField, Min(0f)]
    float iFrameTiming;

    public float Health = 100;

    SimpleTimer timer;

    void Start()
    {
        timer = new SimpleTimer(iFrameTiming);
    }

    void Update()
    {
        timer.Tick(Time.deltaTime);
    }

    // CharacterController has special collider events.
    void OnControllerColliderHit(ControllerColliderHit collider)
    {
        if(collider.gameObject.CompareTag("Enemy"))
        {
            if(timer.IsFinished == true)
            {
                Health = Health - 10;
                timer.Reset();
                Debug.Log("Amount of Health: " + Health);
            }
        }
    }
}
