using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Escena del juego")]
    public string gameSceneName = "mainScene_jesus";

    [Header("Paneles del Menú")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject controlsPanel;

    [Header("Fondos del Menú")]
    public Image backgroundImage;
    public Sprite mainBackgroundSprite;
    public Sprite settingsBackgroundSprite;
    public Sprite controlsBackgroundSprite;

    [Header("Control de Sonido")]
    public Slider volumeSlider;
    public TMP_Text volumeValueText;

    [Header("Controles Configurables (Textos de los botones)")]
    public TMP_Text healKeyText;
    public TMP_Text pickupKeyText;
    public TMP_Text dropKeyText;

    private string waitingForAction = "";

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        UpdateVolumeLabel(savedVolume);
        UpdateKeyLabels();
        ShowMainPanel();
    }

    private void Update()
    {
        if (string.IsNullOrEmpty(waitingForAction) || Keyboard.current == null) return;

        foreach (var key in Keyboard.current.allKeys)
        {
            if (key != null && key.wasPressedThisFrame)
            {
                string keyName = key.name.ToUpper();
                PlayerPrefs.SetString("Key_" + waitingForAction, keyName);
                PlayerPrefs.Save();
                waitingForAction = "";
                UpdateKeyLabels();
                break;
            }
        }
    }

    // Ya no reasigna tecla porque ahora se cura con Clic Izquierdo
    public void RebindHealKey()
    {
        waitingForAction = "";
        UpdateKeyLabels();
    }

    public void RebindPickupKey()
    {
        waitingForAction = "Pickup";
        if (pickupKeyText != null) pickupKeyText.text = "Presiona una tecla...";
    }

    public void RebindDropKey()
    {
        waitingForAction = "Drop";
        if (dropKeyText != null) dropKeyText.text = "Presiona una tecla...";
    }

    private void UpdateKeyLabels()
    {
        if (healKeyText != null)
            healKeyText.text = "CURAR / USAR: CLIC IZQ";

        if (pickupKeyText != null)
            pickupKeyText.text = "RECOGER: " + PlayerPrefs.GetString("Key_Pickup", "E");

        if (dropKeyText != null)
            dropKeyText.text = "SOLTAR: " + PlayerPrefs.GetString("Key_Drop", "G");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowMainPanel()
    {
        waitingForAction = "";
        UpdateKeyLabels();
        if (backgroundImage != null && mainBackgroundSprite != null)
            backgroundImage.sprite = mainBackgroundSprite;

        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (backgroundImage != null && settingsBackgroundSprite != null)
            backgroundImage.sprite = settingsBackgroundSprite;

        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    public void OpenControls()
    {
        if (backgroundImage != null && controlsBackgroundSprite != null)
            backgroundImage.sprite = controlsBackgroundSprite;

        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
        UpdateVolumeLabel(volume);
    }

    private void UpdateVolumeLabel(float volume)
    {
        if (volumeValueText != null)
            volumeValueText.text = "VOLUMEN: " + Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}