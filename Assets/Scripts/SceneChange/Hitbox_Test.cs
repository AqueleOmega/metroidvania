using UnityEngine;
using UnityEngine.SceneManagement;

public class Hitbox_Test : MonoBehaviour
{
    [SerializeField] private string cenaDesejada;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Oi");
        if (collision.transform.CompareTag("Player"))
        {
            Debug.Log("Oi");
            SceneManager.LoadScene(cenaDesejada);
        }
    }
}
