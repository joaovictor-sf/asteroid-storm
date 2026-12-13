using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Variáveis de Jogo")]
    public int pontos = 0;
    public int vidas = 3;
    public int vidasIniciais = 3;
    public bool jogoAtivo = false;

    [Header("Configurações de Dificuldade")]
    public int pontosParaAumentarDificuldade = 50;
    private int proximoNivelDificuldade = 50;

    [Header("Referências de UI")]
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoVidas;
    public GameObject painelGameOver;

    [Header("Menus e UI")]
    public GameObject painelMainMenu;
    public GameObject hudGameplay;
    public PlayerController player;

    [Header("Pause")]
    public GameObject painelPause;
    public bool jogoPausado = false;

    [Header("Recorde / High Score")]
    public int melhorScore = 0;
    public TextMeshProUGUI textoMelhorScore;
    private const string CHAVE_MELHOR_SCORE = "MelhorScore";

    [Header("Atraso de UI")]
    public float atrasoBotao = 1f;
    private bool executandoAcaoBotao = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarMusicaMainMenu();
        }

        jogoAtivo = false;
        jogoPausado = false;
        Time.timeScale = 1f;

        if (painelMainMenu != null) painelMainMenu.SetActive(true);
        if (hudGameplay != null) hudGameplay.SetActive(false);
        if (painelPause != null) painelPause.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(false);

        melhorScore = PlayerPrefs.GetInt(CHAVE_MELHOR_SCORE, 0);
        AtualizarUI();

        ResetarValoresPartida();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (jogoAtivo)
            {
                AlternarPause();
            }
            else if (!jogoPausado && (painelGameOver == null || !painelGameOver.activeSelf))
            {
                SairDoJogo();
            }
        }
    }

    public void AlternarPause()
    {
        if (jogoPausado)
        {
            ResumirJogo();
        }
        else
        {
            PausarJogo();
        }
    }

    public void PausarJogo()
    {
        jogoPausado = true;
        Time.timeScale = 0f;
        if (painelPause != null) painelPause.SetActive(true);
    }

    public void ResumirJogo()
    {
        jogoPausado = false;
        Time.timeScale = 1f;
        if (painelPause != null) painelPause.SetActive(false);
    }

    public void VoltarParaMainMenu()
    {
        Time.timeScale = 1f;
        jogoPausado = false;
        jogoAtivo = false;

        StopAllCoroutines();

        if (painelPause != null) painelPause.SetActive(false);
        if (hudGameplay != null) hudGameplay.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(false);
        if (painelMainMenu != null) painelMainMenu.SetActive(true);

        ResetarValoresPartida();
        LimparAsteroidesDaCena();

        if (player != null)
        {
            player.StopAllCoroutines();
            player.transform.position = new Vector3(0f, player.posYForaDaTela, 0f);
            player.AtualizarAparenciaNave(vidas);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarMusicaMainMenu();
        }

        RetomarSpawners();
    }

    public void SairPeloPause()
    {
        Time.timeScale = 1f;
        SairDoJogo();
    }

    private void LimparAsteroidesDaCena()
    {
        GameObject[] asteroides = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject asteroide in asteroides)
        {
            Destroy(asteroide);
        }
    }

    public void SairDoJogo()
    {
        Debug.Log("Saindo do jogo...");

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

    public void IniciarJogo()
    {
        Time.timeScale = 1f;
        jogoPausado = false;
        jogoAtivo = false; // Só vira true quando a nave termina de entrar

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarMusicaGameplay();
        }

        StopAllCoroutines();

        if (painelMainMenu != null) painelMainMenu.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(false);
        if (painelPause != null) painelPause.SetActive(false);
        if (hudGameplay != null) hudGameplay.SetActive(true);

        ResetarValoresPartida();
        LimparAsteroidesDaCena();
        RetomarSpawners();

        if (player != null)
        {
            player.StopAllCoroutines();
            player.AtualizarAparenciaNave(vidas);
            StartCoroutine(player.EntrarEmCena());
        }
    }

    private void ResetarValoresPartida()
    {
        pontos = 0;
        vidas = vidasIniciais;
        proximoNivelDificuldade = pontosParaAumentarDificuldade;
        AtualizarUI();
    }

    private void RetomarSpawners()
    {
        AsteroidSpawner spawner = FindAnyObjectByType<AsteroidSpawner>();
        if (spawner != null)
        {
            spawner.ReiniciarSpawner();
        }

        CollectibleSpawner collectibleSpawner = FindAnyObjectByType<CollectibleSpawner>();
        if (collectibleSpawner != null)
        {
            collectibleSpawner.ReiniciarSpawner();
        }
    }

    public void AdicionarPontos(int quantidade)
    {
        if (!jogoAtivo) return;

        pontos += quantidade;
        AtualizarUI();

        if (pontos >= proximoNivelDificuldade)
        {
            AumentarDificuldade();
            proximoNivelDificuldade += pontosParaAumentarDificuldade;
        }
    }

    void AumentarDificuldade()
    {
        AsteroidSpawner spawner = FindAnyObjectByType<AsteroidSpawner>();
        if (spawner != null)
        {
            spawner.AumentarVelocidadeAsteroides(1.1f);
        }
    }

    public void PerderVida()
    {
        if (!jogoAtivo) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.TocarColisaoAsteroide();
        }

        vidas--;
        AtualizarUI();

        if (player != null)
        {
            player.AtualizarAparenciaNave(vidas);
        }

        if (vidas <= 0)
        {
            GameOver();
        }
    }

    void AtualizarUI()
    {
        if (textoPontos != null)
        {
            textoPontos.text = "Pontos: " + pontos;
        }
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
        if (textoMelhorScore != null)
        {
            textoMelhorScore.text = "Melhor Score: " + melhorScore;
        }
    }

    void GameOver()
    {
        jogoAtivo = false;

        if (player != null)
        {
            player.PararMovimento();
        }

        AsteroidSpawner spawner = FindAnyObjectByType<AsteroidSpawner>();
        if (spawner != null)
        {
            spawner.PararGeracaoAsteroides();
        }

        CollectibleSpawner collectibleSpawner = FindAnyObjectByType<CollectibleSpawner>();
        if (collectibleSpawner != null)
        {
            collectibleSpawner.PararGeracaoColetaveis();
        }

        StartCoroutine(LimparAsteroidesGradualmente());

        if (pontos > melhorScore)
        {
            melhorScore = pontos;
            PlayerPrefs.SetInt(CHAVE_MELHOR_SCORE, melhorScore);
            PlayerPrefs.Save();
        }
    }

    IEnumerator LimparAsteroidesGradualmente()
    {
        GameObject[] todosAsteroidesObj = GameObject.FindGameObjectsWithTag("Enemy");

        yield return new WaitForSeconds(0.2f);

        float tempoTotalEfeito = 1.0f;
        float intervaloCalculado = todosAsteroidesObj.Length > 0 ? tempoTotalEfeito / todosAsteroidesObj.Length : 0.1f;
        float intervalo = Mathf.Clamp(intervaloCalculado, 0.05f, 0.2f);

        for (int i = 0; i < todosAsteroidesObj.Length; i++)
        {
            if (todosAsteroidesObj[i] != null)
            {
                Asteroid ast = todosAsteroidesObj[i].GetComponent<Asteroid>();
                if (ast != null)
                {
                    ast.PararMovimento();
                }

                Destroy(todosAsteroidesObj[i], 0.5f);

                yield return new WaitForSeconds(intervalo);
            }
        }

        yield return new WaitForSeconds(0.5f);

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
        }
    }

    public void ReiniciarJogo()
    {
        //Time.timeScale = 1f;
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        IniciarJogo();
    }

    public void IniciarJogoComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => IniciarJogo()));
    }

    public void ReiniciarJogoComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => ReiniciarJogo()));
    }

    public void ResumirJogoComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => ResumirJogo()));
    }

    public void VoltarParaMainMenuComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => VoltarParaMainMenu()));
    }

    public void SairDoJogoComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => SairDoJogo()));
    }

    public void SairPeloPauseComAtraso()
    {
        StartCoroutine(ExecutarAcaoComAtraso(() => SairPeloPause()));
    }

    private IEnumerator ExecutarAcaoComAtraso(System.Action acao)
    {
        if (executandoAcaoBotao) yield break;
        executandoAcaoBotao = true;

        yield return new WaitForSecondsRealtime(atrasoBotao);

        executandoAcaoBotao = false;
        acao?.Invoke();
    }
}