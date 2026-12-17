using UnityEngine;
using UnityEngine.SceneManagement;

public class endMenuController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnTitleClick()
    {
        SceneManager.LoadScene("StartScene");
    }
}
