using UnityEngine;

public class SynchronizatorKolaRuletki : MonoBehaviour
{
    public enum KolorPola
    {
        Zielone,
        Czerwone,
        Czarne
    }

    [Header("Referencje")]
    [SerializeField] private RectTransform kolo;
    [Tooltip("Przesuniêcie w stopniach, jeœli '0' na obrazku nie jest idealnie na godzinie 12:00")]
    [SerializeField] private float przesuniecieKata = 0f;

    // Kolejnoœæ pól zgodna z europejskim uk³adem na Twoim kole (zgodnie ze wskazówkami zegara od 0)
    private static readonly int[] KolejnoscLiczb =
    {
        0, 32, 15, 19, 4, 21, 2, 25, 17, 34, 6, 27, 13, 36, 11, 30, 8, 23, 10,
        5, 24, 16, 33, 14, 31, 9, 22, 18, 29, 7, 28, 12, 35, 3, 26
    };

    private static readonly int[] CzerwoneLiczby =
    {
        1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36
    };

    public static KolorPola PobierzKolorLiczby(int liczba)
    {
        if (liczba == 0) return KolorPola.Zielone;
        for (int i = 0; i < CzerwoneLiczby.Length; i++)
        {
            if (CzerwoneLiczby[i] == liczba) return KolorPola.Czerwone;
        }
        return KolorPola.Czarne;
    }

    /// <summary>
    /// Zwraca liczbê i kolor znajduj¹ce siê aktualnie pod górnym wskaŸnikiem.
    /// </summary>
    public (int liczba, KolorPola kolor) OdczytajPolePodWskaznikiem()
    {
        if (kolo == null) return (0, KolorPola.Zielone);

        int liczbaPol = KolejnoscLiczb.Length; // 37
        float katNaPole = 360f / liczbaPol;

        // Gdy ko³o obraca siê w lewo (+Z), pole przesuwa siê w stronê wskaŸnika u góry
        float kat = (kolo.eulerAngles.z + przesuniecieKata) % 360f;
        if (kat < 0f) kat += 360f;

        int indeks = Mathf.FloorToInt(kat / katNaPole) % liczbaPol;
        int wylosowanaLiczba = KolejnoscLiczb[indeks];
        return (wylosowanaLiczba, PobierzKolorLiczby(wylosowanaLiczba));
    }

    /// <summary>
    /// Zwraca k¹t Z (0..360), na którym wskazana liczba znajdzie siê pod wskaŸnikiem.
    /// </summary>
    public float KatDlaLiczby(int liczba)
    {
        int liczbaPol = KolejnoscLiczb.Length;
        float katNaPole = 360f / liczbaPol;

        for (int i = 0; i < liczbaPol; i++)
        {
            if (KolejnoscLiczb[i] == liczba)
            {
                float srodekPola = (i + 0.5f) * katNaPole;
                float kat = (srodekPola - przesuniecieKata) % 360f;
                if (kat < 0f) kat += 360f;
                return kat;
            }
        }
        return 0f;
    }
}