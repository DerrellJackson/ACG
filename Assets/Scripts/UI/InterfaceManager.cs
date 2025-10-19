using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Fusion;
using UnityEngine.UI;

public class InterfaceManager : MonoBehaviour
{
    #region Singleton

    public static InterfaceManager instance;

    private void Awake()
    {
        if (instance)
        {
            Debug.LogWarning("Instance already exists!");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    #endregion

    [Header("------ Canvases ------")]
    public Canvas mainCanvas;
    public Canvas worldCanvas;
    [Space]
    [Header("------ Screens ------")]
    public UIScreen MainMenuScreen;
    public UIScreen playerSettingScreen;
    public UIScreen gameplayHUD;
    public UIScreen sessionConnectScreen;
    public UIScreen combatScreen;
    public InventoryHandler inventoryHandler;
    public InventoryHandler shopInventoryHandler;
    public QuestsHandler questHandler;
    public DialogueHandler dialogueSystem;

    [Header("------Player Setting Colors ------")]
    public Image[] BG;   // Bright backgrounds
    public Image[] DBG;  // Dark backgrounds
    public Image[] LBG;  // Light backgrounds
    public Toggle[] LRBG;  // Toggle backgrounds
    public Button[] BRBG;   // Button backgrounds
    public Image[] CheckMarks;  //Only add the top ones do not make life difficult

    [Space]
    [Header("------ HUD ------")]
    public TMP_Text currencyText;
    public TMP_Text roomNameText;
    public TMP_Text playerCounterText;
    public Animator playerIconAnimator;
    [Space]
    [Header("------ Player Settings Screen ------")]
    public TMP_InputField nicknameInputfield;
    public TextMeshProUGUI raceName;
    public TextMeshProUGUI racePassive;
    public TextMeshProUGUI raceDesc;

    [Space]
    [Header("---CombatUI---")]
    public TextMeshProUGUI enemyName;
    public TextMeshProUGUI enemyLevel;
    public TextMeshProUGUI enemyHealth;
    public TextMeshProUGUI enemyMaxHealth;
    public Image enemyIcon;   //null for now until I make the images

    public TextMeshProUGUI playerName;
    public TextMeshProUGUI playerLevel;
    public TextMeshProUGUI playerHealth;
    public TextMeshProUGUI playerMaxHealth;
    public Image playerIcon;

    [Space]
    [Header("---PlayerStats Screen---")]
    public TextMeshProUGUI playerNameStat;
    public TextMeshProUGUI playerLevelStat;
    public TextMeshProUGUI playerLevelUpPointsStat;
    public TextMeshProUGUI playerHealthStat;
    public TextMeshProUGUI playerDefenceStat;
    public TextMeshProUGUI playerDamageStat;
    public TextMeshProUGUI playerSpeedStat;
    public TextMeshProUGUI playerEvasionStat;
    public TextMeshProUGUI playerAccStat;
    public TextMeshProUGUI playerRaceNameStat;

    [Space]
    [Header("---OtherStats Screen---")]
    public TextMeshProUGUI timesJumped;


    public void SetNickname(string nick)
    {
        LocalData.nickname = nick;
    }

    public void SetRace()
    {
        if (CharacterVisual.PreviewCharacter != null)
        {
            // Cache target colors BEFORE SetRaceColors updates the UI
            Color32 selectedColor = CharacterVisual.PreviewCharacter.SelectedRaceColor;
            float darkenFactor = 0.85f;
            float brightenFactor = 1.15f;

            Color32 darkerColor = new Color32(
                (byte)(selectedColor.r * darkenFactor),
                (byte)(selectedColor.g * darkenFactor),
                (byte)(selectedColor.b * darkenFactor),
                selectedColor.a
            );

            Color32 lighterColor = new Color32(
                (byte)Mathf.Clamp(selectedColor.r * brightenFactor, 0, 255),
                (byte)Mathf.Clamp(selectedColor.g * brightenFactor, 0, 255),
                (byte)Mathf.Clamp(selectedColor.b * brightenFactor, 0, 255),
                selectedColor.a
            );

            // Now update background colors
            SetRaceColors();

            // Then update text content and lerp to the correct new colors
            raceName.text = CharacterVisual.PreviewCharacter.SelectedRace;
            StartCoroutine(LerpTMPColor(raceName, raceName.color, darkerColor, 0.5f));

            racePassive.text = "Passive: " + CharacterVisual.PreviewCharacter.StartingPerkName;
            StartCoroutine(LerpTMPColor(racePassive, racePassive.color, lighterColor, 0.5f));

            raceDesc.text = CharacterVisual.PreviewCharacter.RaceDescription;
            StartCoroutine(LerpTMPColor(raceDesc, raceDesc.color, Color.black, 0.5f));
        }
        else
        {
            raceName.text = "Unknown";
            Debug.LogWarning("PreviewCharacter not assigned.");
        }
    }
    IEnumerator LerpTMPColor(TMPro.TextMeshProUGUI targetText, Color startColor, Color endColor, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            targetText.color = Color.Lerp(startColor, endColor, elapsed / duration);
            yield return null;
        }
        targetText.color = endColor;
    }
    public void SetRaceColors()
    {
        Color32 selectedColor = CharacterVisual.PreviewCharacter.SelectedRaceColor;
        float darkenFactor = 0.85f;
        float brightenFactor = 1.15f;

        Color32 darkerColor = new Color32(
            (byte)(selectedColor.r * darkenFactor),
            (byte)(selectedColor.g * darkenFactor),
            (byte)(selectedColor.b * darkenFactor),
            selectedColor.a
        );

        Color32 disabledColor = new Color32(
            (byte)Mathf.Clamp(selectedColor.r * (darkenFactor - .25f), 0, 255),
            (byte)Mathf.Clamp(selectedColor.g * (darkenFactor - .25f), 0, 255),
            (byte)Mathf.Clamp(selectedColor.b * (darkenFactor - .25f), 0, 255),
            selectedColor.a
        );

        Color32 lighterColor = new Color32(
            (byte)Mathf.Clamp(selectedColor.r * brightenFactor, 0, 255),
            (byte)Mathf.Clamp(selectedColor.g * brightenFactor, 0, 255),
            (byte)Mathf.Clamp(selectedColor.b * brightenFactor, 0, 255),
            selectedColor.a
        );

        Color32 highlightColor = new Color32(
            (byte)Mathf.Clamp(selectedColor.r * (brightenFactor + .15f), 0, 255),
            (byte)Mathf.Clamp(selectedColor.g * (brightenFactor + .15f), 0, 255),
            (byte)Mathf.Clamp(selectedColor.b * (brightenFactor + .15f), 0, 255),
            selectedColor.a
        );

        float lerpDuration = 0.5f;

        foreach (Image img in BG)
        {
            if (img != null)
                StartCoroutine(LerpGraphicColor(img, img.color, selectedColor, lerpDuration));
        }

        foreach (Image img in DBG)
        {
            if (img != null)
                StartCoroutine(LerpGraphicColor(img, img.color, darkerColor, lerpDuration));
        }

        foreach (Image img in LBG)
        {
            if (img != null)
                StartCoroutine(LerpGraphicColor(img, img.color, lighterColor, lerpDuration));
        }

        foreach (Toggle toggle in LRBG)
        {
            if (toggle != null)
            {
                ColorBlock cb = toggle.colors;
                cb.normalColor = darkerColor;
                cb.highlightedColor = highlightColor;
                cb.disabledColor = disabledColor;
                toggle.colors = cb;
            }
        }
        foreach (Button button in BRBG)
        {
            if (button != null)
            {
                ColorBlock cb = button.colors;
                cb.normalColor = darkerColor;
                cb.highlightedColor = highlightColor;
                cb.disabledColor = disabledColor;
                button.colors = cb;
            }
        }
        foreach (Image img in CheckMarks)
        {
            if (img != null)
            {
                StartCoroutine(LerpGraphicColor(img, img.color, highlightColor, lerpDuration));

                if (img.GetComponent<Shadow>() == null)
                {
                    Shadow shadow = img.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0, 0, 0, 0.5f);
                    shadow.effectDistance = new Vector2(2f, -2f);
                    shadow.useGraphicAlpha = true;
                }
            }
        }
    }
    IEnumerator LerpGraphicColor(Graphic graphic, Color startColor, Color endColor, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            graphic.color = Color.Lerp(startColor, endColor, elapsed / duration);
            yield return null;
        }
        graphic.color = endColor;
    }

    public void PrintPlayerCount(int currentCount, int maxCount)
    {
        playerCounterText.text = $"{currentCount}/{maxCount}";
    }

    public void PlayerIconShake()
    {
        if (playerIconAnimator.gameObject.activeInHierarchy)
            playerIconAnimator.SetTrigger("Shake");
    }

    public void PrintCurrency(Inventory inv)
    {
        currencyText.text = $"{inv.Currency:0000}";
    }

    public void PrintCurrency(NetworkRunner runner)
    {
        PrintCurrency(runner.GetPlayerObject(runner.LocalPlayer).GetBehaviour<Inventory>());
    }

    public void ConfirmPlayerSettings()
    {
        UIScreen.activeScreen.BackTo(gameplayHUD);
    }

    public void ConfirmleaveSessionHook()
    {
        Matchmaker.Instance.Runner.Shutdown();
    }
    public void TemporarilyDisableAllToggles(float duration)
    {
        Toggle[] allToggles = FindObjectsOfType<Toggle>(includeInactive: true);
        StartCoroutine(DisableRoutine(allToggles, duration));
    }

    private IEnumerator DisableRoutine(Toggle[] toggles, float duration)
    {
        foreach (var toggle in toggles)
        {
            toggle.interactable = false;
        }

        yield return new WaitForSeconds(duration);

        foreach (var toggle in toggles)
        {
            toggle.interactable = true;
        }
    }

}