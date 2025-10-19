using System.Collections;
using UnityEngine;
public class LevelSystem : MonoBehaviour
{
    public Transform levelUITransform;
    private WorldUIText levelUpWorldUI = null;
    public LevelBase socialXP = new LevelBase();
    public LevelBase huntingXP = new LevelBase();
    public LevelBase medicalXP = new LevelBase();

    private Character character;

    public void Initialize(Character owner)
    {
        character = owner;

        socialXP.categoryName = "Social";
        huntingXP.categoryName = "Hunting";
        medicalXP.categoryName = "Medical";

        socialXP.OnLevelUp += OnAnyCategoryLevelUp;
        huntingXP.OnLevelUp += OnAnyCategoryLevelUp;
        medicalXP.OnLevelUp += OnAnyCategoryLevelUp;
    }
    public int OverallLevel
    {
        get
        {
            int totalProgress =
                (socialXP.currentLevel - 1) +
                (huntingXP.currentLevel - 1) +
                (medicalXP.currentLevel - 1);

            return 1 + totalProgress; // Overall level starts at 1
        }
    }
    private void OnAnyCategoryLevelUp(int newLevel)
    {
        character.LevelUpPoints++;
        character.Level = OverallLevel;
        //LevelUpSkills can be used to increase specific skills, this is why it has all these numbers after for a stat to increase just 1 skill.
        //Reminder: Hp - Dmg - Def - Speed - Acc - Evasion
        //         (F  - F   - F   - Int   - Int - Int)
        character.LevelUpSkills(1.2f, 1.2f, 1.2f, 1, 1, 1);

        StartCoroutine(LevelUpWorldSpace());

        Debug.Log($"[LevelSystem] Overall Level updated to {character.Level}");

        Debug.Log($"Overall level = {character.Level}" +
            $"  Social level = {socialXP.currentLevel}" +
            $"  Hunting level = {huntingXP.currentLevel}" +
            $"  Medical level = {medicalXP.currentLevel}" +
            $"  Social XP until next level: {socialXP.currentXP} / {socialXP.xpToNextLevel}" +
            $"  Hunting XP until next level: {huntingXP.currentXP} / {huntingXP.xpToNextLevel}" +
            $"  Medical XP until next level: {medicalXP.currentXP} / {medicalXP.xpToNextLevel}");
    }
    IEnumerator LevelUpWorldSpace()
    {
        int previousLevel = OverallLevel - 1;
        int newLevel = OverallLevel;

        if (levelUpWorldUI == null)
        {
            levelUpWorldUI = Instantiate(
                ResourcesManager.instance.worldUITextPrefab,
                InterfaceManager.instance.worldCanvas.transform);
        }

        var text = levelUpWorldUI.worldNicknameText;
        Color flashColor = Color.white;

        switch (lastCategoryLeveledUp)
        {
            case XPType.Social: flashColor = new Color(0.4f, 0.9f, 1f); break;    // Light blue
            case XPType.Hunting: flashColor = new Color(1f, 0.3f, 0.3f); break;   // Red
            case XPType.Medical: flashColor = new Color(0.5f, 1f, 0.5f); break;   // Green
        }
        var originalScale = text.transform.localScale;

       
        text.alpha = 0f;
        levelUpWorldUI.Init(previousLevel.ToString(), levelUITransform);
        text.color = Color.gray;
        yield return FadeTextAlpha(text, 0f, 1f, 1f);
        
        yield return new WaitForSeconds(0.3f);

        // Step 2: Flash + bounce after full visibility
        StartCoroutine(BounceText(text.transform));
        
        text.color = flashColor;
        levelUpWorldUI.Init(newLevel.ToString(), levelUITransform);

        yield return new WaitForSeconds(2f);

        yield return FadeTextAlpha(text, 1f, 0f, 1f);

    }

    IEnumerator FadeTextAlpha(TMPro.TMP_Text text, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            text.alpha = Mathf.Lerp(from, to, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        text.alpha = to;
    }

    IEnumerator BounceText(Transform target)
    {
        float bounceDuration = 0.3f;
        float elapsed = 0f;
        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * 1.3f;

        while (elapsed < bounceDuration)
        {
            float t = Mathf.Sin((elapsed / bounceDuration) * Mathf.PI);
            target.localScale = Vector3.Lerp(originalScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.localScale = originalScale;
    }
    private XPType lastCategoryLeveledUp;

    public void AddXP(XPType type, int amount)
    {
        lastCategoryLeveledUp = type;

        switch (type)
        {
            case XPType.Social: socialXP.AddXP(amount); break;
            case XPType.Hunting: huntingXP.AddXP(amount); break;
            case XPType.Medical: medicalXP.AddXP(amount); break;
        }
    }
}