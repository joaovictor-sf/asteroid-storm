using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Músicas (BGM)")]
    public AudioClip musicaMainMenu;
    public AudioClip musicaGameplay;
    [Range(0f, 1f)] public float volumeMusica = 0.3f;

    [Header("Efeitos Sonoros (SFX)")]
    public AudioClip sfxUI;
    public AudioClip sfxColetavel;
    [Range(0f, 1f)] public float multiplicadorVolumeColetavel = 0.4f;
    public AudioClip sfxColisaoAsteroide;
    public AudioClip sfxExplosaoAsteroide;
    [Range(0f, 1f)] public float volumeSFX = 0.8f;

    [Header("Volume Geral (Master)")]
    [Range(0f, 1f)] public float volumeMaster = 1f;

    [Header("UI do Painel Options")]
    public GameObject painelOptions;
    public Slider sliderMaster;
    public Slider sliderBackground;
    public Slider sliderSFX;

    private AudioSource fonteMusica;
    private AudioSource fonteSFX;

    private const string CHAVE_MASTER = "VolumeMaster";
    private const string CHAVE_MUSICA = "VolumeMusica";
    private const string CHAVE_SFX = "VolumeSFX";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        fonteMusica = gameObject.AddComponent<AudioSource>();
        fonteMusica.loop = true;
        fonteMusica.playOnAwake = false;

        fonteSFX = gameObject.AddComponent<AudioSource>();
        fonteSFX.loop = false;
        fonteSFX.playOnAwake = false;

        CarregarVolumes();
        SincronizarSliders();
        AplicarVolumeMusica();
    }

    private void CarregarVolumes()
    {
        volumeMaster = PlayerPrefs.GetFloat(CHAVE_MASTER, volumeMaster);
        volumeMusica = PlayerPrefs.GetFloat(CHAVE_MUSICA, volumeMusica);
        volumeSFX = PlayerPrefs.GetFloat(CHAVE_SFX, volumeSFX);
    }

    private void SincronizarSliders()
    {
        if (sliderMaster != null) sliderMaster.SetValueWithoutNotify(volumeMaster);
        if (sliderBackground != null) sliderBackground.SetValueWithoutNotify(volumeMusica);
        if (sliderSFX != null) sliderSFX.SetValueWithoutNotify(volumeSFX);
    }

    public void DefinirVolumeMaster(float valor)
    {
        volumeMaster = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(CHAVE_MASTER, volumeMaster);
        AplicarVolumeMusica();
    }

    public void DefinirVolumeBackground(float valor)
    {
        volumeMusica = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(CHAVE_MUSICA, volumeMusica);
        AplicarVolumeMusica();
    }

    public void DefinirVolumeSFX(float valor)
    {
        volumeSFX = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(CHAVE_SFX, volumeSFX);
    }

    private void AplicarVolumeMusica()
    {
        if (fonteMusica != null)
        {
            fonteMusica.volume = volumeMaster * volumeMusica;
        }
    }

    public void AbrirOptions()
    {
        SincronizarSliders();
        if (painelOptions != null) painelOptions.SetActive(true);
    }

    public void FecharOptions()
    {
        PlayerPrefs.Save();
        if (painelOptions != null) painelOptions.SetActive(false);
    }

    public void TocarMusicaMainMenu()
    {
        TocarMusica(musicaMainMenu);
    }

    public void TocarMusicaGameplay()
    {
        TocarMusica(musicaGameplay);
    }

    private void TocarMusica(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: clip de música está vazio (null)!");
            return;
        }

        if (fonteMusica.clip == clip && fonteMusica.isPlaying)
        {
            AplicarVolumeMusica();
            return;
        }

        fonteMusica.clip = clip;
        AplicarVolumeMusica();
        fonteMusica.mute = false;
        fonteMusica.Play();
    }

    public void TocarSFX(AudioClip clip, float variacaoPitch = 0.05f, float escalaVolume = 1f)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: clip de SFX está vazio (null)!");
            return;
        }

        fonteSFX.pitch = Random.Range(1f - variacaoPitch, 1f + variacaoPitch);
        fonteSFX.mute = false;
        float volumeFinal = volumeMaster * volumeSFX * escalaVolume;
        fonteSFX.PlayOneShot(clip, volumeFinal);
    }

    public void TocarUI() => TocarSFX(sfxUI, 0f, 1f);
    public void TocarColetavel() => TocarSFX(sfxColetavel, 0.05f, multiplicadorVolumeColetavel);
    public void TocarColisaoAsteroide() => TocarSFX(sfxColisaoAsteroide, 0.05f, 1f);
    public void TocarExplosaoAsteroide() => TocarSFX(sfxExplosaoAsteroide, 0.05f, 1f);
}