using UnityEngine;
using UnityEngine.SceneManagement;

public class BahasaSelectorUI : MonoBehaviour
{
    // Fungsi ini dipanggil dari tombol Bahasa Indonesia
    public void PilihBahasaIndonesia()
    {
        PlayerPrefs.SetString("bahasa", "ID");
        PlayerPrefs.SetInt("level", 0);
        SceneManager.LoadScene("Game0_ID");

        KumpulanSuara.instance.Panggil_sfx(0);
    }

    // Fungsi ini dipanggil dari tombol Bahasa Dayak
    public void PilihBahasaDayak()
    {
        PlayerPrefs.SetString("bahasa", "DY");
        PlayerPrefs.SetInt("level", 0);
        SceneManager.LoadScene("Game0_DY");

        KumpulanSuara.instance.Panggil_sfx(0);
    }

    // Fungsi ini dipanggil dari tombol Bahasa Inggris
    public void PilihBahasaInggris()
    {
        PlayerPrefs.SetString("bahasa", "EN");
        PlayerPrefs.SetInt("level", 0);
        SceneManager.LoadScene("Game0_EN");

        KumpulanSuara.instance.Panggil_sfx(0);
    }
}
