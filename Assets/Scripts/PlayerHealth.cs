using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int lives = 3;
    public Transform respawnPoint;

    public void TakeDamage(float damage)
    {
        AudioManager.instance.PlayHurt();
        lives--;
        HUDManager.instance.UpdateLives(lives);

        if (lives <= 0)
        {
            PlayerPrefs.SetInt("FinalScore", ScoreManager.instance.score);
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            Respawn();
        }
    }

    void Respawn()
    {
        transform.position = respawnPoint.position;
    }
}
