using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something touched the coin: " + other.name);

        Debug.Log("Player collected coin!");
        Destroy(gameObject);
    }
}