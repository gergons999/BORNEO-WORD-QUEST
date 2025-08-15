using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasPengaturan : MonoBehaviour
{
    [Header("Audio")]
    public Slider Slider_SFX, Slider_BGM;

    [Header("Reset Skor (opsional)")]
    [Tooltip("Daftar kode bahasa yang dipakai untuk high score, misal: ID, EN, DY")]
    public string[] KodeBahasa = new string[] { "ID", "EN", "DY" };

    [Tooltip("Panel konfirmasi reset (opsional). Kosongkan jika tidak ingin konfirmasi.")]
    public GameObject PanelKonfirmasiReset;

    [Tooltip("Teks konfirmasi (opsional) di dalam panel konfirmasi.")]
    public Text TeksKonfirmasiReset;

    [Tooltip("Teks status/feedback (opsional) di halaman pengaturan.")]
    public Text TeksStatus;

    private void OnEnable()
    {
        if (KumpulanSuara.instance != null)
        {
            if (Slider_SFX != null) Slider_SFX.value = KumpulanSuara.instance.source_sfx.volume;
            if (Slider_BGM != null) Slider_BGM.value = KumpulanSuara.instance.source_bgm.volume;
        }
    }

    public void UbahVolume(bool SFX)
    {
        if (KumpulanSuara.instance == null) return;

        if (SFX)
        {
            KumpulanSuara.instance.source_sfx.volume = Slider_SFX != null ? Slider_SFX.value : KumpulanSuara.instance.source_sfx.volume;
        }
        else
        {
            KumpulanSuara.instance.source_bgm.volume = Slider_BGM != null ? Slider_BGM.value : KumpulanSuara.instance.source_bgm.volume;
        }
    }

    // ===================== RESET SKOR =====================

    // Panggil dari tombol "Reset Skor" di Pengaturan
    public void TampilkanKonfirmasiReset()
    {
        if (PanelKonfirmasiReset != null)
        {
            PanelKonfirmasiReset.SetActive(true);
            if (TeksKonfirmasiReset != null)
                TeksKonfirmasiReset.text = "Reset semua skor tertinggi untuk semua bahasa?";
        }
        else
        {
            // Jika tidak memakai panel konfirmasi, langsung reset
            ResetSemuaSkor();
        }
    }

    // Panggil dari tombol "Ya" pada panel konfirmasi
    public void KonfirmasiReset_Ya()
    {
        ResetSemuaSkor();
        if (PanelKonfirmasiReset != null) PanelKonfirmasiReset.SetActive(false);
    }

    // Panggil dari tombol "Tidak" pada panel konfirmasi
    public void KonfirmasiReset_Tidak()
    {
        if (PanelKonfirmasiReset != null) PanelKonfirmasiReset.SetActive(false);
        TampilkanStatus("Dibatalkan.");
    }

    private void ResetSemuaSkor()
    {
        // Hapus kunci lama gabungan jika masih ada
        if (PlayerPrefs.HasKey("score"))
            PlayerPrefs.DeleteKey("score");

        // Hapus semua HS_<kodeBahasa>
        if (KodeBahasa != null)
        {
            foreach (var kode in KodeBahasa)
            {
                if (string.IsNullOrEmpty(kode)) continue;
                string key = $"HS_{kode}";
                if (PlayerPrefs.HasKey(key))
                    PlayerPrefs.DeleteKey(key); // atau SetInt(key, 0) jika ingin tetap ada dengan nilai 0
            }
        }

        PlayerPrefs.Save();
        TampilkanStatus("Semua skor tertinggi berhasil direset.");
    }

    private void TampilkanStatus(string msg)
    {
        if (TeksStatus != null) TeksStatus.text = msg;
        Debug.Log(msg);
    }
}

