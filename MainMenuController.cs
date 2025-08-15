using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void MulaiGame()
    {
        SceneManager.LoadScene("PilihBahasa"); // ganti sesuai nama scene selector Anda
    }
}
