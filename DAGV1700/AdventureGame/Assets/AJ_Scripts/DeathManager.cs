using UnityEngine;

public class DeathManager : MonoBehaviour
{
    public FloatData playerHealth;
    public SceneLoader sceneLoader;

    private bool isDead = false;

    void Update()
    {
        if (playerHealth.Value <= 0 && !isDead)
        {
            isDead = true;
            sceneLoader.LoadDeathScreen();
        }
    }
}