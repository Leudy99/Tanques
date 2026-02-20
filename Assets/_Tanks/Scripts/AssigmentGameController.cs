using System.Collections;
using UnityEngine;
using TMPro;

namespace Tanks.Complete
{
    public class AssignmentGameController : MonoBehaviour
    {
        [Header("Players (root objects)")]
        public GameObject player1Tank;
        public GameObject player2Tank;

        [Header("Spawn Points")]
        public Transform spawnP1;
        public Transform spawnP2;

        [Header("UI")]
        public TMP_Text topRightInfo;
        public TMP_Text timerText;

        [Header("Score UI (Top Left)")]
        public TMP_Text player1ScoreText;
        public TMP_Text player2ScoreText;
        public Color32 player1LabelColor = new Color32(43, 108, 255, 255);
        public Color32 player2LabelColor = new Color32(229, 57, 53, 255);

        [Header("Round UI")]
        public GameObject roundPanel;
        public TMP_Text roundText;
        public float roundIntroSeconds = 2f;

        [Header("Game Over UI")]
        public GameObject gameOverPanel;
        public TMP_Text gameOverTitle;
        public TMP_Text gameOverDetails;

        [Header("Rules")]
        public int maxLosses = 5;
        public float matchTimeSeconds = 4f * 60f;
        private int p1Losses;
        private int p2Losses;
        private int p1Wins;
        private int p2Wins;
        private int roundNumber = 1;
        private float elapsedTime;
        private float remainingTime;
        private bool gameEnded;
        private bool roundLocked;

        [Header("Obstacles (Enemy Blockers)")]
        public GameObject obstaclePrefab;
        public Transform obstaclePointsRoot;
        public int obstaclesToSpawn = 50;
        public bool randomizeObstacles = true;

        private readonly System.Collections.Generic.List<GameObject> spawnedObstacles = new System.Collections.Generic.List<GameObject>();

        private void Start()
        {
            Time.timeScale = 1f;

            remainingTime = matchTimeSeconds;
            elapsedTime = 0f;

            gameEnded = false;
            roundLocked = false;

            p1Losses = 0;
            p2Losses = 0;
            p1Wins = 0;
            p2Wins = 0;

            RefreshScoreUI();

            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (roundPanel != null) roundPanel.SetActive(false);

            StartCoroutine(BeginRoundRoutine(roundNumber));
        }

        private void Update()
        {
            if (gameEnded) return;

            if (!roundLocked)
            {
                elapsedTime += Time.deltaTime;
                remainingTime -= Time.deltaTime;

                if (remainingTime <= 0f)
                {
                    remainingTime = 0f;
                    UpdateTimerUI();
                    EndGameBothLoseByTime();
                    return;
                }

                UpdateTimerUI();

                if (player1Tank != null && !player1Tank.activeInHierarchy)
                {
                    p1Losses++;
                    p2Wins++;
                    RefreshScoreUI();

                    if (CheckFinalEnd()) return;

                    roundNumber++;
                    StartCoroutine(NextRoundRoutine(roundNumber));
                }

                if (player2Tank != null && !player2Tank.activeInHierarchy)
                {
                    p2Losses++;
                    p1Wins++;
                    RefreshScoreUI();

                    if (CheckFinalEnd()) return;

                    roundNumber++;
                    StartCoroutine(NextRoundRoutine(roundNumber));
                }
            }
            else
            {
                UpdateTimerUI();
            }
        }

        private bool CheckFinalEnd()
        {
            if (p1Losses >= maxLosses || p2Losses >= maxLosses)
            {
                if (p1Losses >= maxLosses && p2Losses >= maxLosses)
                {
                    EndGameDraw("EMPATE", "Ambos llegaron al límite de derrotas.");
                }
                else if (p1Losses >= maxLosses)
                {
                    EndGameWinner(winnerPlayerNumber: 2, winnerScore: p2Wins);
                }
                else
                {
                    EndGameWinner(winnerPlayerNumber: 1, winnerScore: p1Wins);
                }

                return true;
            }

            return false;
        }

        private IEnumerator BeginRoundRoutine(int round)
        {
            roundLocked = true;

            ResetTanksToSpawn();
            SpawnObstacles();

            if (roundPanel != null) roundPanel.SetActive(true);
            if (roundText != null) roundText.text = $"ROUND {round}";

            yield return new WaitForSeconds(roundIntroSeconds);

            if (roundPanel != null) roundPanel.SetActive(false);
            roundLocked = false;
        }

        private IEnumerator NextRoundRoutine(int round)
        {
            roundLocked = true;

            yield return new WaitForSeconds(0.5f);

            ResetTanksToSpawn();
            SpawnObstacles();

            if (roundPanel != null) roundPanel.SetActive(true);
            if (roundText != null) roundText.text = $"ROUND {round}";

            yield return new WaitForSeconds(roundIntroSeconds);

            if (roundPanel != null) roundPanel.SetActive(false);
            roundLocked = false;
        }

        private void ResetTanksToSpawn()
        {
            if (player1Tank != null) player1Tank.SetActive(true);
            if (player2Tank != null) player2Tank.SetActive(true);

            if (player1Tank != null && spawnP1 != null)
            {
                player1Tank.transform.SetPositionAndRotation(spawnP1.position, spawnP1.rotation);
                ResetPhysics(player1Tank);
            }

            if (player2Tank != null && spawnP2 != null)
            {
                player2Tank.transform.SetPositionAndRotation(spawnP2.position, spawnP2.rotation);
                ResetPhysics(player2Tank);
            }
        }

        private void ResetPhysics(GameObject tank)
        {
            var rb = tank.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        private void ClearObstacles()
        {
            for (int i = 0; i < spawnedObstacles.Count; i++)
            {
                if (spawnedObstacles[i] != null)
                    Destroy(spawnedObstacles[i]);
            }
            spawnedObstacles.Clear();
        }
        private void SpawnObstacles()
        {
            if (obstaclePrefab == null) return;
            if (obstaclePointsRoot == null) return;

            ClearObstacles();

            Transform[] all = obstaclePointsRoot.GetComponentsInChildren<Transform>(true);

            var points = new System.Collections.Generic.List<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != obstaclePointsRoot)
                    points.Add(all[i]);
            }

            if (points.Count == 0) return;

            int count = Mathf.Clamp(obstaclesToSpawn, 0, points.Count);

            if (!randomizeObstacles)
            {
                for (int i = 0; i < count; i++)
                {
                    Transform p = points[i];
                    if (p == null) continue;

                    GameObject obj = Instantiate(obstaclePrefab, p.position, p.rotation);
                    spawnedObstacles.Add(obj);
                }
                return;
            }

            var used = new System.Collections.Generic.HashSet<int>();

            for (int i = 0; i < count; i++)
            {
                int idx;
                do
                {
                    idx = Random.Range(0, points.Count);
                } while (used.Contains(idx));

                used.Add(idx);

                Transform p = points[idx];
                if (p == null) continue;

                GameObject obj = Instantiate(obstaclePrefab, p.position, p.rotation);
                spawnedObstacles.Add(obj);
            }
        }
        private void RefreshScoreUI()
        {
            if (player1ScoreText != null)
            {
                string p1Hex = ColorUtility.ToHtmlStringRGB(player1LabelColor);
                player1ScoreText.text = $"<color=#{p1Hex}><b>PLAYER 1:</b></color> <color=#FFFFFF><b>{p1Wins}</b></color>";
            }

            if (player2ScoreText != null)
            {
                string p2Hex = ColorUtility.ToHtmlStringRGB(player2LabelColor);
                player2ScoreText.text = $"<color=#{p2Hex}><b>PLAYER 2:</b></color> <color=#FFFFFF><b>{p2Wins}</b></color>";
            }
        }

        private void EndGameWinner(int winnerPlayerNumber, int winnerScore)
        {
            ClearObstacles();

            gameEnded = true;

            if (roundPanel != null) roundPanel.SetActive(false);

            if (gameOverPanel != null) gameOverPanel.SetActive(true);

            if (gameOverTitle != null)
            {
                Color32 winnerColor = (winnerPlayerNumber == 1) ? player1LabelColor : player2LabelColor;
                string hex = ColorUtility.ToHtmlStringRGB(winnerColor);

                gameOverTitle.text =
                    $"<color=#{hex}><b>PLAYER {winnerPlayerNumber}</b></color> <color=#FFFFFF><b>GANA EL JUEGO!</b></color>";
            }

            string timeStr = FormatTime(elapsedTime);

            if (gameOverDetails != null)
            {
                gameOverDetails.text =
                    $"PUNTUACIÓN: {winnerScore}\n" +
                    $"TIEMPO TOTAL: {timeStr}";
            }

            Time.timeScale = 0f;
        }

        private void EndGameBothLoseByTime()
        {
            ClearObstacles();

            gameEnded = true;

            if (roundPanel != null) roundPanel.SetActive(false);

            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (gameOverTitle != null) gameOverTitle.text = "TIEMPO AGOTADO!";

            string timeStr = FormatTime(matchTimeSeconds);

            if (gameOverDetails != null)
            {
                gameOverDetails.text =
                    $"AMBOS JUGADORES PIERDEN\n";
            }

            Time.timeScale = 0f;
        }

        private void EndGameDraw(string title, string details)
        {
            ClearObstacles();
            
            gameEnded = true;

            if (roundPanel != null) roundPanel.SetActive(false);

            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            if (gameOverTitle != null) gameOverTitle.text = title;
            if (gameOverDetails != null) gameOverDetails.text = details;

            Time.timeScale = 0f;
        }

        private void UpdateTimerUI()
        {
            if (timerText == null) return;
            timerText.text = $"Tiempo: {FormatTime(remainingTime)}";
        }

        private string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int min = s / 60;
            int sec = s % 60;
            return $"{min:00}:{sec:00}";
        }
    }
}