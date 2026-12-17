using UnityEngine;

public class WskaznikOdginanie : MonoBehaviour
{
    [Header("Referencje")]
    [SerializeField] private RectTransform kolo;
    [SerializeField] private int liczbaPol = 37;

    [Header("Ustawienia odbicia")]
    [SerializeField] private float katOdgiecia = 22f;
    [SerializeField] private float szybkoscPowrotu = 14f;

    private int ostatniIndeksPola = -1;
    private float aktualneOdgiecie = 0f;
    private float bazowyKatZ;

    void Start()
    {
        bazowyKatZ = transform.localEulerAngles.z;
    }

    void Update()
    {
        if (kolo == null || liczbaPol <= 0) return;

        float katKola = kolo.eulerAngles.z;
        float katNaPole = 360f / liczbaPol;
        int aktualnyIndeks = Mathf.FloorToInt(katKola / katNaPole);

        if (ostatniIndeksPola != -1 && aktualnyIndeks != ostatniIndeksPola)
        {
            aktualneOdgiecie = katOdgiecia;
        }

        ostatniIndeksPola = aktualnyIndeks;

        aktualneOdgiecie = Mathf.Lerp(aktualneOdgiecie, 0f, Time.deltaTime * szybkoscPowrotu);
        transform.localEulerAngles = new Vector3(0f, 0f, bazowyKatZ + aktualneOdgiecie);
    }
}