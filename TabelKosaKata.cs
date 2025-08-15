using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class KosaKata
{
    public string Indo;
    public string English;
    public string Dayak;
}

public class TabelKosaKata : MonoBehaviour
{
    public GameObject itemPrefab;
    public Transform contentParent;

    private List<KosaKata> daftarKata = new List<KosaKata>()
{
    new KosaKata{ Indo="Satu", English="One", Dayak="Ije" },
    new KosaKata{ Indo="Dua", English="Two", Dayak="Due" },
    new KosaKata{ Indo="Tiga", English="Three", Dayak="Tilu" },
    new KosaKata{ Indo="Empat", English="Four", Dayak="Epat" },
    new KosaKata{ Indo="Lima", English="Five", Dayak="Lime" },
    new KosaKata{ Indo="Enam", English="Six", Dayak="Jahawen" },
    new KosaKata{ Indo="Tujuh", English="Seven", Dayak="Uju" },
    new KosaKata{ Indo="Delapan", English="Eight", Dayak="Hanya" },
    new KosaKata{ Indo="Sembilan", English="Nine", Dayak="Jalatien" },
    new KosaKata{ Indo="Sepuluh", English="Ten", Dayak="Sepulu" },
    new KosaKata{ Indo="Sebelas", English="Eleven", Dayak="Ije belas" },
    new KosaKata{ Indo="Dua belas", English="Twelve", Dayak="Due belas" },
    new KosaKata{ Indo="Tiga belas", English="Thirteen", Dayak="Telu belas" },
    new KosaKata{ Indo="Empat belas", English="Fourteen", Dayak="Epat belas" },
    new KosaKata{ Indo="Lima belas", English="Fifteen", Dayak="Lime belas" },
    new KosaKata{ Indo="Enam belas", English="Sixteen", Dayak="Jahawen belas" },
    new KosaKata{ Indo="Tujuh belas", English="Seventeen", Dayak="Uju belas" },
    new KosaKata{ Indo="Delapan belas", English="Eighteen", Dayak="Hanya belas" },
    new KosaKata{ Indo="Sembilan belas", English="Nineteen", Dayak="Tien belas" },
    new KosaKata{ Indo="Dua puluh", English="Twenty", Dayak="Due pulu" },
    new KosaKata{ Indo="Merah", English="Red", Dayak="Bahandang" },
    new KosaKata{ Indo="Hitam", English="Black", Dayak="Babilem" },
    new KosaKata{ Indo="Kuning", English="Yellow", Dayak="Bahenda" },
    new KosaKata{ Indo="Hijau", English="Green", Dayak="Bahijau" },
    new KosaKata{ Indo="Putih", English="White", Dayak="Baputi" },
    new KosaKata{ Indo="Rumah", English="House", Dayak="Huma" },
    new KosaKata{ Indo="Air", English="Water", Dayak="Danum" },
    new KosaKata{ Indo="Api", English="Fire", Dayak="Apui" },
    new KosaKata{ Indo="Daun", English="Leaf", Dayak="Dawen" },
    new KosaKata{ Indo="Jendela", English="Window", Dayak="Basenguk" },
    new KosaKata{ Indo="Pintu", English="Door", Dayak="Batunggang" },
    new KosaKata{ Indo="Anjing", English="Dog", Dayak="Asu" },
    new KosaKata{ Indo="Kucing", English="Cat", Dayak="Pusa" },
    new KosaKata{ Indo="Katak", English="Frog", Dayak="Bakatak" },
    new KosaKata{ Indo="Ayam", English="Chicken", Dayak="Manuk" },
    new KosaKata{ Indo="Lebah", English="Bee", Dayak="Bajanyi" },
    new KosaKata{ Indo="Belut", English="Eel", Dayak="Lindung" },
    new KosaKata{ Indo="Belalang", English="Grasshopper", Dayak="Sangkalap" },
    new KosaKata{ Indo="Ulat", English="Caterpillar", Dayak="Uret" },
    new KosaKata{ Indo="Ular", English="Snake", Dayak="Handipe" },
    new KosaKata{ Indo="Ikan", English="Fish", Dayak="Lauk" },
    new KosaKata{ Indo="Tikus", English="Mouse", Dayak="Belawau" },
    new KosaKata{ Indo="Angsa", English="Goose", Dayak="Gangsa" },
    new KosaKata{ Indo="Kepala", English="Head", Dayak="Takulu" },
    new KosaKata{ Indo="Hidung", English="Nose", Dayak="Irung" },
    new KosaKata{ Indo="Mulut", English="Mouth", Dayak="Nyama" },
    new KosaKata{ Indo="Gigi", English="Teeth", Dayak="Kesinga" },
    new KosaKata{ Indo="Telinga", English="Ear", Dayak="Pinding" },
    new KosaKata{ Indo="Leher", English="Neck", Dayak="Uyat" },
    new KosaKata{ Indo="Tangan", English="Hand", Dayak="Lenge" },
    new KosaKata{ Indo="Kaki", English="Leg", Dayak="Pai" },
    new KosaKata{ Indo="Rambut", English="Hair", Dayak="Balaw" },
    new KosaKata{ Indo="Lidah", English="Tongue", Dayak="Jela" }
};


    void Start()
    {
        TampilkanKosaKata();
    }

    void TampilkanKosaKata()
    {
        foreach (KosaKata kata in daftarKata)
        {
            GameObject obj = Instantiate(itemPrefab, contentParent);
            obj.transform.localScale = Vector3.one;

            TMP_Text indo = obj.transform.Find("Text_Indo").GetComponent<TMP_Text>();
            TMP_Text eng = obj.transform.Find("Text_English").GetComponent<TMP_Text>();
            TMP_Text dayak = obj.transform.Find("Text_Dayak").GetComponent<TMP_Text>();

            indo.text = kata.Indo;
            eng.text = kata.English;
            dayak.text = kata.Dayak;
        }
    }
}
