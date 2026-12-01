using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoinFlipHierarchy : MonoBehaviour
{
    [Header("Obiekty z Hierarchy")]
    [SerializeField] private GameObject headsImageObject; // Obiekt monety ORZEŁ
    [SerializeField] private GameObject tailsImageObject; // Obiekt monety RESZKA
    [SerializeField] private Button spinButton;          // Przycisk SPIN

    [Header("Ustawienia animacji")]
    [SerializeField] private float spinDuration = 5f;     // Czas trwania przełączania (5 sekund)
    [SerializeField] private float switchInterval = 0.1f;  // Co ile sekund zmiana widoczności

    private bool isSpinning = false;

    private void Awake()
    {
        if (spinButton != null)
        {
            spinButton.onClick.AddListener(OnSpinClicked);
        }
    }

    private void OnDestroy()
    {
        if (spinButton != null)
        {
            spinButton.onClick.RemoveListener(OnSpinClicked);
        }
    }

    public void OnSpinClicked()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinRoutine());
        }
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;

        // Zablokowanie przycisku SPIN na czas rzutu
        if (spinButton != null)
            spinButton.interactable = false;

        // Losowanie ostatecznego wyniku z prawdopodobieństwem 1/2
        // true = Orzeł (Heads), false = Reszka (Tails)
        bool finalResultIsHeads = Random.Range(0, 2) == 0;

        float elapsed = 0f;
        bool showHeads = true;

        // Naprzemienne przełączanie widoczności obiektów przez 5 sekund
        while (elapsed < spinDuration)
        {
            SetCoinState(showHeads);
            showHeads = !showHeads;

            float waitTime = Mathf.Min(switchInterval, spinDuration - elapsed);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;
        }

        // Ustawiamy wylosowany wynik końcowy
        SetCoinState(finalResultIsHeads);

        // Odblokowanie przycisku SPIN
        if (spinButton != null)
            spinButton.interactable = true;

        isSpinning = false;

        Debug.Log(finalResultIsHeads ? "Wypadł ORZEŁ!" : "Wypadła RESZKA!");
    }

    private void SetCoinState(bool isHeadsVisible)
    {
        if (headsImageObject != null)
            headsImageObject.SetActive(isHeadsVisible);

        if (tailsImageObject != null)
            tailsImageObject.SetActive(!isHeadsVisible);
    }
}