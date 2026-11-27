using UnityEngine;
using UnityEngine.SceneManagement;

namespace SubwayRunner
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References")]
        public PlayerController player;
        public CameraController cameraController;

        [Header("Game Stats")]
        public int score = 0;
        public int coins = 0;
        public int highScore = 0;
        public bool isGameOver = false;

        private float startZ = 0f;
        private const string HIGH_SCORE_KEY = "SubwayRunner_HighScore";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        }

        private void Start()
        {
            if (player != null)
            {
                startZ = player.transform.position.z;
            }
        }

        private void Update()
        {
            if (!isGameOver && player != null)
            {
                float distance = Mathf.Max(0f, player.transform.position.z - startZ);
                score = Mathf.FloorToInt(distance * 2f) + (coins * 50);

                if (score > highScore)
                {
                    highScore = score;
                }
            }

            if (isGameOver)
            {
                if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                {
                    RestartGame();
                }
            }
        }

        public void AddCoin()
        {
            if (isGameOver) return;
            coins++;
        }

        public void OnPlayerDied()
        {
            if (isGameOver) return;
            isGameOver = true;

            if (cameraController != null)
            {
                cameraController.TriggerShake(0.4f, 0.5f);
            }

            // Save High Score
            if (score > PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0))
            {
                PlayerPrefs.SetInt(HIGH_SCORE_KEY, score);
                PlayerPrefs.Save();
            }
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnGUI()
        {
            // Setup GUI styling
            GUIStyle scoreStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            scoreStyle.normal.textColor = Color.white;

            GUIStyle coinStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            coinStyle.normal.textColor = new Color(1f, 0.85f, 0.2f); // Golden yellow

            GUIStyle subStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleLeft
            };
            subStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);

            // Top HUD Banner
            GUI.Box(new Rect(15, 15, 290, 110), GUIContent.none);
            GUI.Label(new Rect(30, 22, 260, 32), $"SCORE: {score:N0}", scoreStyle);
            GUI.Label(new Rect(30, 56, 260, 30), $"COINS: {coins}", coinStyle);
            GUI.Label(new Rect(30, 88, 260, 24), $"BEST: {highScore:N0}   SPEED: {(player != null ? player.currentSpeed : 0):F0} m/s", subStyle);

            // Controls Tip at the bottom
            if (!isGameOver && Time.timeSinceLevelLoad < 7f)
            {
                GUIStyle tipStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 15,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                tipStyle.normal.textColor = Color.white;
                GUI.Box(new Rect(Screen.width * 0.5f - 220, Screen.height - 60, 440, 40), 
                    "[A / D] Lane Switch   •   [SPACE / W] Jump   •   [S] Slide", tipStyle);
            }

            // Game Over Popup
            if (isGameOver)
            {
                // Semi-transparent backdrop
                float boxWidth = 420;
                float boxHeight = 310;
                Rect rect = new Rect((Screen.width - boxWidth) * 0.5f, (Screen.height - boxHeight) * 0.5f, boxWidth, boxHeight);

                GUI.Box(rect, GUIContent.none);

                GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 38,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                titleStyle.normal.textColor = new Color(1f, 0.25f, 0.25f);

                GUIStyle resultStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 20,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                resultStyle.normal.textColor = Color.white;

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 20,
                    fontStyle = FontStyle.Bold
                };

                GUI.Label(new Rect(rect.x, rect.y + 25, boxWidth, 45), "GAME OVER", titleStyle);
                GUI.Label(new Rect(rect.x, rect.y + 85, boxWidth, 30), $"FINAL SCORE: {score:N0}", resultStyle);
                GUI.Label(new Rect(rect.x, rect.y + 120, boxWidth, 30), $"COINS COLLECTED: {coins}", resultStyle);
                GUI.Label(new Rect(rect.x, rect.y + 155, boxWidth, 30), $"ALL-TIME BEST: {highScore:N0}", resultStyle);

                if (GUI.Button(new Rect(rect.x + 60, rect.y + 215, boxWidth - 120, 55), "PLAY AGAIN (Space / R)", buttonStyle))
                {
                    RestartGame();
                }
            }
        }
    }
}
