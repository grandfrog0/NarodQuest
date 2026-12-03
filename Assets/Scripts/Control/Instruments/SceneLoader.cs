using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void Reload()
    {
        GoScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoScene(int index)
    {
        SceneManager.LoadScene(index);
    }
    public void GoScene(string text)
    {
        SceneManager.LoadScene(text);
    }
}
