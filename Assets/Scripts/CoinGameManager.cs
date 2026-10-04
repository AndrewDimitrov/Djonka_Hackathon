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


    [Header("Reward")]
    [Tooltip("Where the score comes from. Leave empty to find it in the scene.")]
    [SerializeField] private CoinScoreUI scoreUI;
    [Tooltip("Coins per coin collected, paid once when the round ends.")]
    [SerializeField] private int coinsPerPoint = 2;


    private void Awake()
    {
        // If you didn't manually assign spawners, find all of them in the scene automatically!
        if (spawners == null || spawners.Length == 0)
        {
            spawners = FindObjectsByType<CoinSpawner>(FindObjectsSortMode.None);
        }


        if (scoreUI == null) scoreUI = FindFirstObjectByType<CoinScoreUI>();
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


        // Paid once at the end, not per coin: picking up a coin shouldn't be a
        // separate server-bound transaction.
        int score = scoreUI != null ? scoreUI.GetScore() : 0;
        int paid = MinigameReward.Pay(score * coinsPerPoint);


        centerText.text = $"TIME'S UP!\n{score} collected · {MinigameReward.Describe(paid)}";
    }
}