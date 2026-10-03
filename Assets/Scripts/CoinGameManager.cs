using System.Collections;
using UnityEngine;
using TMPro;

public class CoinGameManager : MonoBehaviour
{
    [Header("Spawners")]
    [Tooltip("Leave this empty to automatically find ALL spawners in the scene!")]
    [SerializeField] private CoinSpawner[] spawners;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI centerText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Match Settings")]
    [SerializeField] private float gameDuration = 30f;

    private void Awake()
    {
        // If you didn't manually assign spawners, find all of them in the scene automatically!
        if (spawners == null || spawners.Length == 0)
        {
            spawners = FindObjectsByType<CoinSpawner>(FindObjectsSortMode.None);
        }
    }

    private void Start()
    {
        StartCoroutine(GameLoopRoutine());
    }

    private IEnumerator GameLoopRoutine()
    {
        // --- 1. COUNTDOWN PHASE ---
        timerText.gameObject.SetActive(false);
        centerText.gameObject.SetActive(true);

        centerText.text = "3";
        yield return new WaitForSeconds(1f);

        centerText.text = "2";
        yield return new WaitForSeconds(1f);

        centerText.text = "1";
        yield return new WaitForSeconds(1f);

        centerText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        centerText.gameObject.SetActive(false);

        // --- 2. START ALL SPAWNERS ---
        timerText.gameObject.SetActive(true);

        foreach (CoinSpawner spawner in spawners)
        {
            if (spawner != null)
                spawner.StartSpawning();
        }

        // --- 3. GAMEPLAY TIMER ---
        float timeRemaining = gameDuration;

        while (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.CeilToInt(Mathf.Max(0, timeRemaining)).ToString();
            yield return null;
        }

        // --- 4. STOP ALL SPAWNERS ---
        foreach (CoinSpawner spawner in spawners)
        {
            if (spawner != null)
                spawner.StopSpawning();
        }

        timerText.text = "Time: 0";
        centerText.gameObject.SetActive(true);
        centerText.text = "TIME'S UP!";
    }
}