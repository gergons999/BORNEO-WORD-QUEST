using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KumpulanSuara : MonoBehaviour
{
    public static KumpulanSuara instance;

    public AudioClip[] Clip;  

    public AudioSource source_sfx; // untuk efek suara (SFX)
    public AudioSource source_bgm; // untuk background music (BGM)

    private void Awake()
    {
        // Singleton pattern untuk memastikan hanya ada satu instance yang hidup
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject); // agar tidak hilang saat pindah scene
        }
        else
        {
            Destroy(gameObject); // hapus duplikat
        }
    }

    /// <summary>
    /// Memainkan efek suara (SFX) berdasarkan index dari array Clip.
    /// </summary>
    /// <param name="id">Index dari Clip</param>
    public void Panggil_sfx(int id)
    {
         source_sfx.PlayOneShot(Clip[id]);
    }
        

   
}
