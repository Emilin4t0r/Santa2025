using UnityEngine;

public class Flare : MonoBehaviour
{
    public GameObject sphere;
    public Rigidbody rb;

    public void TurnOn(float launchForce)
    {
        sphere.SetActive(true);
        rb.isKinematic = false;
        rb.AddForce(Random.insideUnitSphere * launchForce, ForceMode.Impulse);
    }
}
