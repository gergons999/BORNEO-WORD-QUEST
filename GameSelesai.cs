using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSelesai : MonoBehaviour
{
    public Text Teks_Score;        // skor run saat ini
    public Text Teks_TotalScore;   // high score per-bahasa
    public Text Teks_LabelBahasa;  // (opsional) tampilkan kode bahasa aktif, hubungkan di Inspector jika ada

    void Start()
    {
        // Ambil bahasa aktif dari PlayerPrefs (contoh: "ID", "EN", "DY")
        string kodeBahasa = PlayerPrefs.GetString("bahasa", "ID");

        // Bentuk kunci high score per bahasa
        string keyHighScore = $"HS_{kodeBahasa}";

        // Ambil high score sebelumnya untuk bahasa ini
        int highScoreSebelumnya = PlayerPrefs.GetInt(keyHighScore, 0);

        // Update high score jika skor sekarang lebih tinggi
        if (Data.DataScore > highScoreSebelumnya)
        {
            highScoreSebelumnya = Data.DataScore;
            PlayerPrefs.SetInt(keyHighScore, highScoreSebelumnya);
            PlayerPrefs.Save();
        }

        // Tampilkan skor run saat ini
        if (Teks_Score != null)
            Teks_Score.text = Data.DataScore.ToString();

        // Tampilkan high score per bahasa
        if (Teks_TotalScore != null)
            Teks_TotalScore.text = highScoreSebelumnya.ToString();

        // (Opsional) tampilkan label bahasa aktif
        if (Teks_LabelBahasa != null)
            Teks_LabelBahasa.text = kodeBahasa; // contoh output: "ID"
    }
}
