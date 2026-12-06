using UnityEngine;

public class DeathManager : MonoBehaviour
{
    public FloatData playerHealth;
    public SceneLoader sceneLoader;

    private bool isDead = false;

    public string DeathScreen = "DeathScreen";

    void Update()
    {
        if (playerHealth.Value <= 0 && !isDead)
        {
            isDead = true;
            sceneLoader.LoadScene(DeathScreen);
        }
    }
}