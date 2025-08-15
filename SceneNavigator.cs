using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    public void KembaliKeMainMenu()
    {
        SceneManager.LoadScene("Mainmenu"); // Ganti dengan nama scene main menu Anda
    }
}
