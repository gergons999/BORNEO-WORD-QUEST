using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Data
{
    public static int DataLevel = 0;
    public static int DataScore = 0;
    public static int DataWaktu = 0;
    public static int DataDarah = 5;
}

public class GameSystem : MonoBehaviour
{
    public static GameSystem instance;

    [Header("Pengaturan Game")]
    public bool SistemAcak = true;
    public int MaxLevel = 5;
    public int Target;
    public bool GameAktif;
    public bool GameSelesai;
    public int DataSaatIni;

    [Header("UI")]
    public Text Teks_Level;
    public Text Teks_Waktu;
    public Text Teks_Score;
    public Text Teks_HighScore; // <-- opsional: tampilkan HS per bahasa
    public RectTransform UI_Darah;

    [Header("Objek GUI")]
    public GameObject Gui_Pause;
    public GameObject Gui_Transisi;

    [System.Serializable]
    public class DataGame
    {
        public string Nama;
        public Sprite Gambar;
    }

    [Header("Data Bahasa")]
    public DataGame[] DataPermainan;

    [Space]
    public Obj_TempatDrop[] Drop_Tempat;
    public Obj_Drag[] Drag_Obj;

    // ======= INTERNAL =======
    public List<int> _AcakSoal = new List<int>();
    public List<int> _AcakPos = new List<int>();
    int rand, rand2;
    float s;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        GameAktif = false;
        GameSelesai = false;
        Target = Drop_Tempat.Length;

        // Inisialisasi data level pertama (scene yg mengandung "0")
        if (SceneManager.GetActiveScene().name.Contains("0"))
        {
            Data.DataLevel = 0;
            Data.DataScore = 0;
            Data.DataWaktu = 60 * 3; // durasi awal (menit * detik)
            Data.DataDarah = 5;
        }

        if (SistemAcak)
            AcakSoal();

        DataSaatIni = 0;
        GameAktif = true;

        // Pastikan UI awal ter-update termasuk HighScore bahasa aktif
        SetInfoUI();
    }

    void Update()
    {
        if (!GameAktif || GameSelesai) return;

        // Timer
        if (Data.DataWaktu > 0)
        {
            s += Time.deltaTime;
            if (s >= 1f)
            {
                Data.DataWaktu--;
                s = 0f;
            }
        }
        else
        {
            GameKalah();
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(3);
        }

        // Darah habis
        if (Data.DataDarah <= 0)
        {
            GameKalah();
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(3);
        }

        // Selesai target
        if (DataSaatIni >= Target)
        {
            GameMenang();
        }

        SetInfoUI();
    }

    // ======= HIGH SCORE PER BAHASA =======
    string GetKodeBahasa()
    {
        // Contoh kode: "ID", "EN", "DY" dsb.
        return PlayerPrefs.GetString("bahasa", "ID");
    }

    int GetHighScoreBahasa(string kode = null)
    {
        if (string.IsNullOrEmpty(kode)) kode = GetKodeBahasa();
        return PlayerPrefs.GetInt($"HS_{kode}", 0);
    }

    void SimpanHighScoreJikaLebihTinggi()
    {
        string kode = GetKodeBahasa();
        int hsSebelum = GetHighScoreBahasa(kode);
        if (Data.DataScore > hsSebelum)
        {
            PlayerPrefs.SetInt($"HS_{kode}", Data.DataScore);
            PlayerPrefs.Save();
        }
    }

    // ======= GAME STATE =======
    void GameKalah()
    {
        GameAktif = false;
        GameSelesai = true;

        // Simpan HS per bahasa
        SimpanHighScoreJikaLebihTinggi();

        Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("GameSelesai");
    }

    void GameMenang()
    {
        GameAktif = false;
        GameSelesai = true;

        // Simpan HS per bahasa
        SimpanHighScoreJikaLebihTinggi();

        if (Data.DataLevel < MaxLevel - 1)
        {
            Data.DataLevel++;

            string kodeBahasa = GetKodeBahasa();
            string nextScene = "Game" + Data.DataLevel + "_" + kodeBahasa;

            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(5);
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("GameSelesai");
            if (KumpulanSuara.instance != null)
            {
                KumpulanSuara.instance.Panggil_sfx(4);
                KumpulanSuara.instance.Panggil_sfx(6);
            }
        }
    }

    // ======= RANDOMISASI SOAL/POSISI =======
    public void AcakSoal()
    {
        _AcakSoal.Clear();
        _AcakPos.Clear();

        _AcakSoal = new List<int>(new int[Drag_Obj.Length]);

        // Pilih index unik untuk teks/ID drag
        for (int i = 0; i < _AcakSoal.Count; i++)
        {
            rand = Random.Range(1, DataPermainan.Length);
            while (_AcakSoal.Contains(rand))
                rand = Random.Range(1, DataPermainan.Length);

            _AcakSoal[i] = rand;

            // Set ID dan Teks pada objek drag
            Drag_Obj[i].ID = rand - 1;
            Drag_Obj[i].Teks.text = DataPermainan[rand - 1].Nama;
        }

        _AcakPos = new List<int>(new int[Drop_Tempat.Length]);

        // Mapping acak untuk target drop + sprite gambar
        for (int i = 0; i < _AcakPos.Count; i++)
        {
            rand2 = Random.Range(1, _AcakSoal.Count + 1);
            while (_AcakPos.Contains(rand2))
                rand2 = Random.Range(1, _AcakSoal.Count + 1);

            _AcakPos[i] = rand2;

            // Set ID jawaban yg benar untuk slot drop
            Drop_Tempat[i].Drop.ID = _AcakSoal[rand2 - 1] - 1;
            Drop_Tempat[i].Gambar.sprite = DataPermainan[Drop_Tempat[i].Drop.ID].Gambar;
        }
    }

    // ======= UI =======
    void SetInfoUI()
    {
        if (Teks_Level != null)
            Teks_Level.text = (Data.DataLevel + 1).ToString();

        int Menit = Mathf.FloorToInt(Data.DataWaktu / 60);
        int Detik = Mathf.FloorToInt(Data.DataWaktu % 60);
        if (Teks_Waktu != null)
            Teks_Waktu.text = Menit.ToString("00") + ":" + Detik.ToString("00");

        if (Teks_Score != null)
            Teks_Score.text = Data.DataScore.ToString();

        if (UI_Darah != null)
            UI_Darah.sizeDelta = new Vector2(49f * Mathf.Max(0, Data.DataDarah), 44f);

        // Tampilkan High Score bahasa aktif (opsional)
        if (Teks_HighScore != null)
            Teks_HighScore.text = GetHighScoreBahasa().ToString();
    }

    // ======= PAUSE =======
    public void Btn_Pause(bool pause)
    {
        GameAktif = !pause;
        if (Gui_Pause != null)
            Gui_Pause.SetActive(pause);
    }
}
