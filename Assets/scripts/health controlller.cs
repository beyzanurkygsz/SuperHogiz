using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class healthcontrolller : MonoBehaviour
{
    public int health = 3;
    public Image[] heartimages;
    public Sprite emptyHeart;
    public GameObject deathScreen;


    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("border"))
        {
            Die();
        }
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("obstacle"))
        {
            health -= 1;
            heartimages[health].sprite = emptyHeart;



            if(health <= 0)
            {
                Die();
            }
            else
            {
                transform.position = new Vector3(-15, 1, 0);
            }
        }
    }

    void Die()
    {
        deathScreen.SetActive(true);
    }

    public void restartScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
}