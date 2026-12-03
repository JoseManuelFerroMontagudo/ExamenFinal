using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsNavigation : MonoBehaviour
{
    public void OpenCredits()
    {
        SceneManager.LoadScene("Creditos");
    }

    public void ReturnToMain()
    {
        SceneManager.LoadScene("Main");
    }
}
