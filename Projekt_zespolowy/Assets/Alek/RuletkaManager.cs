using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RuletkaManager : MonoBehaviour
{
    [Header("Elementy do przeci¹gniêcia")]
    public RectTransform kolo;
    public TMP_Text saldoText;
    public TMP_Text wynikText;
    public TMP_InputField stawkaInput;
    public Button spinButton;

    [Header("Ustawienia")]
    public int saldo = 1000;
    public string nazwaScenyMenu = "MainMenu"; // tu póŸniej wpiszecie prawdziw¹ nazwê sceny menu
    public float czasKrecenia = 3.5f;

    private string wybranyKolor = ""; // "czerwone", "czarne", "zielone"
    private bool czyKreci = false;

    void Start()
    {
        OdswiezSaldo();
    }

    public void WybierzCzerwone()
    {
        wybranyKolor = "czerwone";
        wynikText.text = "Wybrano: CZERWONE (x2)";
    }

    public void WybierzCzarne()
    {
        wybranyKolor = "czarne";
        wynikText.text = "Wybrano: CZARNE (x2)";
    }

    public void WybierzZielone()
    {
        wybranyKolor = "zielone";
        wynikText.text = "Wybrano: ZIELONE (x14)";
    }

    public void Zakrec()
    {
        if (czyKreci) return;

        if (wybranyKolor == "")
        {
            wynikText.text = "Najpierw wybierz kolor!";
            return;
        }

        if (!int.TryParse(stawkaInput.text, out int stawka) || stawka <= 0)
        {
            wynikText.text = "Wpisz poprawn¹ stawkê!";
            return;
        }

        if (stawka > saldo)
        {
            wynikText.text = "Za ma³o kasy!";
            return;
        }

        saldo -= stawka;
        OdswiezSaldo();
        StartCoroutine(AnimacjaKrecenia(stawka));
    }

    private IEnumerator AnimacjaKrecenia(int stawka)
    {
        czyKreci = true;
        spinButton.interactable = false;
        wynikText.text = "Ko³o siê krêci...";

        // Losowanie europejskiej ruletki: 0 = zielone, 1-18 = czerwone, 19-36 = czarne
        int numer = Random.Range(0, 37);
        string trafionyKolor;
        if (numer == 0) trafionyKolor = "zielone";
        else if (numer <= 18) trafionyKolor = "czerwone";
        else trafionyKolor = "czarne";

        float startKat = kolo.eulerAngles.z;
        float celKat = startKat - (360f * 5 + Random.Range(0f, 360f));

        float czas = 0f;
        while (czas < czasKrecenia)
        {
            czas += Time.deltaTime;
            float t = Mathf.Clamp01(czas / czasKrecenia);
            float plynnie = 1f - Mathf.Pow(1f - t, 3f);
            float kat = Mathf.Lerp(startKat, celKat, plynnie);
            kolo.eulerAngles = new Vector3(0, 0, kat);
            yield return null;
        }

        if (trafionyKolor == wybranyKolor)
        {
            int mnoznik = (trafionyKolor == "zielone") ? 14 : 2;
            int wygrana = stawka * mnoznik;
            saldo += wygrana;
            wynikText.text = $"Wypad³o: {trafionyKolor.ToUpper()}! Wygrywasz {wygrana}$!";
        }
        else
        {
            wynikText.text = $"Wypad³o: {trafionyKolor.ToUpper()}. Przegrana.";
        }

        OdswiezSaldo();
        czyKreci = false;
        spinButton.interactable = true;
    }

    public void WrocDoMenu()
    {
        SceneManager.LoadScene(nazwaScenyMenu);
    }

    private void OdswiezSaldo()
    {
        saldoText.text = $"Saldo: {saldo} $";
    }
}