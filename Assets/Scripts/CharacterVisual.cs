using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using UnityEngine.UI;

public class CharacterVisual : MonoBehaviour
{
    public GameObject Character;
    public Animator animator;
    public GameObject[] hairGameObjects;
    public GameObject[] hatsGameObjects;
    public GameObject[] accessoryGameObjects;
    public GameObject[] hornsGameObjects;
    public GameObject[] tailsGameObjects;
    public GameObject[] earsGameObjects;
    public GameObject ghostLegs;
    public GameObject shirtIcon;
    public Texture2D[] teethTexture;
    public Texture2D[] shirtIconTexture;
    public Texture2D[] eyeTextures;
    public Texture2D[] mouthTextures;
    public Material normalShader;
    public Material headShader;
    public Material skinShader;
    public Material sockShader;
    public Material shoeShader;
    public Material invisShader;
    public Material transparentShader;
    public Renderer headRenderer, armsRenderer, bodyRenderer, legsRenderer, earsRenderer, iconRenderer;
    public SkinnedMeshRenderer[] hairRenderers;
    public Transform holdPoint;

    [HideInInspector] public string SelectedRace;
    [HideInInspector] public Color SelectedRaceColor;
    [HideInInspector] public int StartingHP;
    [HideInInspector] public int StartingDef;
    [HideInInspector] public int StartingSpeed;
    [HideInInspector] public float MovementSpeed;
    [HideInInspector] public int StartingAcc;
    [HideInInspector] public int StartingDamage;
    [HideInInspector] public int StartingEvasion;
    [HideInInspector] public string RaceNick;
    [HideInInspector] public string StartingPerkName;
    [HideInInspector] public string RaceDescription;
    [HideInInspector] public Texture2D selectedRaceIcon;
    public Texture2D[] raceIcons;

    public static CharacterVisual PreviewCharacter;

    //RACE SELECTIONS, raceIcons needs to be ordered this way as well!!!
    //0 == human, 1 == demon, 2 == angel, 3 == elf, 4 == merling, 5 == dwarf, 6 == goblin, 7 == vampire, 8 == ghost// 

    public Color[] skinColours,topColours,bottomColours,hairColours,eyeColors,iconColors;  

    byte selectedHairIndex, selectedHatIndex, selectedAccessoryIndex, selectedSkinIndex, selectedHornIndex, selectedTailIndex, selectedEarIndex, selectedTeethIndex, selectedLegTypeIndex,
        selectedSkinTypeIndex, selectedCharacterScaleIndex, selectedShirtIconIndex, selectedEyeColorIndex, selectedMouthIndex, selectedRaceIndex;
    byte selectedTopIndex, selectedBottomIndex,selectedHairColourIndex, selectedShirtIconColorIndex;

    void Awake()
    {
        PreviewCharacter = this;
        Color targetColor = skinColours[selectedSkinIndex];

        //weird bug, apparently it saves my last selected skin but nothing else no clue why so I just put the lerp methods in awake.
        // Arms
        Material armsMat = armsRenderer.materials[1];
        Color armsStart = armsMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(armsMat, armsStart, targetColor, 0.1f));

        // Legs
        Material legsMat = legsRenderer.materials[0];
        Color legsStart = legsMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(legsMat, legsStart, targetColor, 0.1f));

        // Head
        Material headMat = headRenderer.materials[0];
        Color headStart = headMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(headMat, headStart, targetColor, 0.1f));
    }

    #region Set Methods

    

    private Coroutine hairTransitionCoroutine;

    public void SetSelectedHair(int index)
    {
        if (index == selectedHairIndex) return;

        int previousIndex = selectedHairIndex;
        selectedHairIndex = (byte)index;

        if (hairTransitionCoroutine != null)
        {
            StopCoroutine(hairTransitionCoroutine);
            hairTransitionCoroutine = null;
        }

        hairTransitionCoroutine = StartCoroutine(TransitionHair(previousIndex, selectedHairIndex, 0.3f));

        if (selectedHairIndex != 6)
        {
            hairRenderers[selectedHairIndex].SetBlendShapeWeight(0, selectedHatIndex == 0 ? 0 : 100);
        }
    }
    IEnumerator TransitionHair(int oldIndex, int newIndex, float duration)
    {
        if (oldIndex < 0 || oldIndex >= hairGameObjects.Length || newIndex < 0 || newIndex >= hairGameObjects.Length)
        {
            Debug.LogWarning($"Hair index out of bounds: old={oldIndex}, new={newIndex}");
            yield break;
        }

        GameObject oldHair = hairGameObjects[oldIndex];
        GameObject newHair = hairGameObjects[newIndex];

        bool oldHasRenderer = oldIndex >= 0 && oldIndex < hairRenderers.Length;
        bool newHasRenderer = newIndex >= 0 && newIndex < hairRenderers.Length;

        Material oldMat = oldHasRenderer ? hairRenderers[oldIndex].material : null;
        Material newMat = newHasRenderer ? hairRenderers[newIndex].material : null;

        // Activate both hairs
        if (oldHair != null) oldHair.SetActive(true);
        if (newHair != null) newHair.SetActive(true);

        // Reset alpha states
        if (oldMat != null) oldMat.SetFloat("_Alpha", 0f); // Fully visible
        if (newMat != null) newMat.SetFloat("_Alpha", 1f); // Fully transparent

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (oldMat != null)
                oldMat.SetFloat("_Alpha", Mathf.Lerp(0f, 1f, t)); // Fade out

            if (newMat != null)
                newMat.SetFloat("_Alpha", Mathf.Lerp(1f, 0f, t)); // Fade in

            yield return null;
        }

        // Finalize states
        if (oldHair != null) oldHair.SetActive(false);
        if (oldMat != null) oldMat.SetFloat("_Alpha", 0f);
        if (newMat != null) newMat.SetFloat("_Alpha", 0f);
    }
    public void SetSelectedHat(int index)
    {
        hatsGameObjects[selectedHatIndex].SetActive(false);
        selectedHatIndex = (byte)index;
        hatsGameObjects[selectedHatIndex].SetActive(true);
        if (selectedHairIndex != 6)
        {
            hairRenderers[selectedHairIndex].SetBlendShapeWeight(0, selectedHatIndex == 0 ? 0 : 100);
        }
    }
    public void SetSelectedAccessory(int index)
    {
        accessoryGameObjects[selectedAccessoryIndex].SetActive(false);
        selectedAccessoryIndex = (byte)index;
        accessoryGameObjects[selectedAccessoryIndex].SetActive(true);
    }
    private Coroutine topColorLerpCoroutine;

    public void SetSelectedTop(int index)
    {
        selectedTopIndex = (byte)index;
        Color targetColor = topColours[selectedTopIndex];

        if (topColorLerpCoroutine != null)
            StopCoroutine(topColorLerpCoroutine);

        topColorLerpCoroutine = StartCoroutine(LerpTopColor(targetColor, 0.3f));
    }

    private IEnumerator LerpTopColor(Color targetColor, float duration)
    {
        float time = 0f;
        Color startArms = armsRenderer.materials[0].GetColor("_Tint");
        //Color startBody = bodyRenderer.materials[0].GetColor("_Tint");
        List<Color> hatStartColors = new List<Color>();
        List<Renderer> hatRenderers = new List<Renderer>();

        //foreach (GameObject hat in hatsGameObjects)
        //{
        //    if (hat.TryGetComponent(out Renderer ren))
        //    {
        //        hatRenderers.Add(ren);
        //        hatStartColors.Add(ren.materials[0].GetColor("_Tint"));
        //    }
        //}

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            armsRenderer.materials[0].SetColor("_Tint", Color.Lerp(startArms, targetColor, t));
           // bodyRenderer.materials[0].SetColor("_Tint", Color.Lerp(startBody, targetColor, t));

            //for (int i = 0; i < hatRenderers.Count; i++)
            //{
            //    hatRenderers[i].materials[0].SetColor("_Tint", Color.Lerp(hatStartColors[i], targetColor, t));
            //}

            yield return null;
        }

        armsRenderer.materials[0].SetColor("_Tint", targetColor);

       // bodyRenderer.materials[0].SetColor("_Tint", targetColor);
        //foreach (Renderer ren in hatRenderers)
        //{
        //    ren.materials[0].SetColor("_Tint", targetColor);
        //}
    }
    private Coroutine bottomColorLerpCoroutine;

    public void SetSelectedBottom(int index)
    {
        selectedBottomIndex = (byte)index;
        Color targetColor = bottomColours[selectedBottomIndex];

        if (bottomColorLerpCoroutine != null)
            StopCoroutine(bottomColorLerpCoroutine);

        bottomColorLerpCoroutine = StartCoroutine(LerpBottomColor(targetColor, 0.3f));

        //this is turned off for now until i find a fix to make legs invert to dark colors
        //if (ghostLegs != null)
        //{
        //    ghostLegs.GetComponent<Renderer>().materials[0].SetColor("_Tint", bottomColours[selectedBottomIndex]);
        //}
    }
    private IEnumerator LerpBottomColor(Color targetColor, float duration)
    {
        float time = 0f;
        Color startBody = bodyRenderer.materials[1].GetColor("_Tint");

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            bodyRenderer.materials[1].SetColor("_Tint", Color.Lerp(startBody, targetColor, t));
            yield return null;
        }

        bodyRenderer.materials[1].SetColor("_Tint", targetColor);
    }

    IEnumerator LerpMaterialColor(Material mat, string property, Color startColor, Color endColor, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            Color lerped = Color.Lerp(startColor, endColor, elapsed / duration);
            mat.SetColor(property, lerped);
            yield return null;
        }
        mat.SetColor(property, endColor);
    }
    IEnumerator LerpMaterialTint(Material mat, Color startColor, Color endColor, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            Color lerped = Color.Lerp(startColor, endColor, elapsed / duration);
            mat.SetColor("_Tint", lerped);
            yield return null;
        }
        mat.SetColor("_Tint", endColor);
    }


    public void SetSelectedSkin(int index)
    {
        selectedSkinIndex = (byte)index;
        Color targetColor = skinColours[selectedSkinIndex];

        // Arms
        Material armsMat = armsRenderer.materials[1];
        Color armsStart = armsMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(armsMat, armsStart, targetColor, 0.5f));

        // Legs
        Material legsMat = legsRenderer.materials[0];
        Color legsStart = legsMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(legsMat, legsStart, targetColor, 0.5f));

        // Head
        Material headMat = headRenderer.materials[0];
        Color headStart = headMat.GetColor("_Tint");
        StartCoroutine(LerpMaterialTint(headMat, headStart, targetColor, 0.5f));

        // Ears
        foreach (GameObject ear in earsGameObjects)
        {
            SkinnedMeshRenderer earMesh = ear.GetComponent<SkinnedMeshRenderer>();
            if (earMesh != null)
            {
                Material[] earMats = earMesh.materials;
                for (int i = 0; i < earMats.Length; i++)
                {
                    Material earMat = earMats[i];
                    Color earStart = earMat.GetColor("_Tint");
                    StartCoroutine(LerpMaterialTint(earMat, earStart, targetColor, 0.5f));
                }
            }
        }
    }
    public void SetSelectedEyeColour(int index)
    {
        selectedEyeColorIndex = (byte)index;
        Material eyeMat = headRenderer.materials[2];
        Color targetColor = eyeColors[selectedEyeColorIndex];
        Color currentColor = eyeMat.GetColor("_Color");

        StopCoroutine("LerpMaterialColor"); // Optional: prevent overlap
        StartCoroutine(LerpMaterialColor(eyeMat, "_Color", currentColor, targetColor, 0.5f));
    }

    private Coroutine hairColorLerpCoroutine;

    public void SetSelectedHairColour(int index)
    {
        selectedHairColourIndex = (byte)index;
        Color targetColor = hairColours[selectedHairColourIndex];

        if (hairColorLerpCoroutine != null)
            StopCoroutine(hairColorLerpCoroutine);

        hairColorLerpCoroutine = StartCoroutine(LerpHairColor(targetColor, 0.3f)); // 0.3s duration
    }

    private IEnumerator LerpHairColor(Color targetColor, float duration)
    {
        float time = 0f;
        List<Color> startColors = new List<Color>();

        // Cache starting colors
        foreach (Renderer renderer in hairRenderers)
        {
            startColors.Add(renderer.material.GetColor("_Tint"));
        }

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            for (int i = 0; i < hairRenderers.Length; i++)
            {
                Color lerped = Color.Lerp(startColors[i], targetColor, t);
                hairRenderers[i].material.SetColor("_Tint", lerped);
            }
            yield return null;
        }

        // Final snap to target color
        foreach (Renderer renderer in hairRenderers)
        {
            renderer.material.SetColor("_Tint", targetColor);
        }
    }
    public void SetSelectedHorn(int index)
    {
        hornsGameObjects[selectedHornIndex].SetActive(false);
        selectedHornIndex = (byte)index;
        hornsGameObjects[selectedHornIndex].SetActive(true);
    }

    public void SetSelectedTail(int index)
    {
        tailsGameObjects[selectedTailIndex].SetActive(false);
        selectedTailIndex = (byte)index;
        tailsGameObjects[selectedTailIndex].SetActive(true);
    }

    public void SetSelectedTeeth(int index)
    {
        selectedTeethIndex = (byte)index;
        headRenderer.materials[7].SetTexture("_Overlay", teethTexture[selectedTeethIndex]);
    }

    public void SetSelectedEar(int index)
    {
        earsGameObjects[selectedEarIndex].SetActive(false);
        selectedEarIndex = (byte)index;
        earsGameObjects[selectedEarIndex].SetActive(true);
        foreach (GameObject ear in earsGameObjects)
        {
            if (ear.GetComponent<SkinnedMeshRenderer>() == null)
            {
                ear.AddComponent<SkinnedMeshRenderer>();
            }
            SkinnedMeshRenderer earMesh = ear.GetComponent<SkinnedMeshRenderer>();
            earMesh.material.SetColor("_Tint", skinColours[selectedSkinIndex]);
        }
    }

    public void SetMouth(int index)
    {
        selectedMouthIndex = (byte)index;
        headRenderer.materials[3].SetTexture("_Overlay", mouthTextures[selectedMouthIndex]);
    }


    public void SetSkinType(int index)
    {
        selectedSkinTypeIndex = (byte)index;
        if (selectedSkinTypeIndex == 0)
        {
            headRenderer.material = headShader;   //this is needed for some reason. Unity just being a problem child again.
                                                  //may have to do with only grabbing 1 mat in the head renderer while others grab all parts who knows.

            Material[] hatRenderers = new Material[hatsGameObjects.Length];
            Material[] normalHair = new Material[hairRenderers.Length];
            Material[] normalHead = new Material[headRenderer.materials.Length];
            Material[] normalArms = new Material[armsRenderer.materials.Length];
            Material[] normalBody = new Material[bodyRenderer.materials.Length];
            Material[] normalLeg = new Material[legsRenderer.materials.Length];
            //HATS
            foreach (GameObject hat in hatsGameObjects)
            {
                if (hat.GetComponent<SkinnedMeshRenderer>() == null)
                {
                    hat.AddComponent<SkinnedMeshRenderer>();
                }
                SkinnedMeshRenderer hatMesh = hat.GetComponent<SkinnedMeshRenderer>();
                Material[] hh = new Material[hatMesh.materials.Length]; for (int i = 0; i < hh.Length; i++) { hh[i] = normalShader; }
                hatMesh.materials = hh;
            }
            //ACCESSORY
            foreach (GameObject accessory in accessoryGameObjects)
            {
                if (accessory.GetComponent<SkinnedMeshRenderer>() == null)
                {
                    accessory.AddComponent<SkinnedMeshRenderer>();
                }
                SkinnedMeshRenderer accessoryMesh = accessory.GetComponent<SkinnedMeshRenderer>();
                Material[] ah = new Material[accessoryMesh.materials.Length]; for (int i = 0; i < ah.Length; i++) { ah[i] = normalShader; }
                accessoryMesh.materials = ah;
            }
            //HAIR
            foreach (SkinnedMeshRenderer mat in hairRenderers)
            {
                Material[] gh = new Material[mat.materials.Length];
                for (int i = 0; i < gh.Length; i++)
                {
                    Material newMat = new Material(normalShader);
                    newMat.SetColor("_Tint", hairColours[selectedHairColourIndex]);
                    gh[i] = newMat;
                }
                mat.materials = gh;
            }

            //HEAD
            for (int i = 0; i < normalHead.Length; i++)
            {
                // Get a copy of the current materials
                Material[] currentMats = headRenderer.materials;

                // Clone the material at index 0 and modify it
                Material newMat = new Material(currentMats[0]); // Preserve original shader and properties
                newMat.SetColor("_Tint", skinColours[selectedSkinIndex]);//Needed Lerp Causes Errors. This fixes.

                // Replace only the first slot
                currentMats[0] = newMat;

                // Reassign the full array
                headRenderer.materials = currentMats;
            }
            //BODY
            for (int i = 0; i < normalBody.Length; i++)
            {
                Material newMat = new Material(normalShader);
                if (i == 0) newMat.SetColor("_Tint", topColours[selectedTopIndex]); // Top layer
                if (i == 1) newMat.SetColor("_Tint", bottomColours[selectedBottomIndex]); // Bottom layer
                normalBody[i] = newMat;
            }
            bodyRenderer.materials = normalBody;

            //ARM
            for (int i = 0; i < normalArms.Length; i++)
            {
                Material newMat;

                if (i == 0)
                {
                    newMat = new Material(skinShader);
                    newMat.SetColor("_Tint", topColours[selectedTopIndex]); // Top color for slot 0
                }
                else
                {
                    newMat = new Material(skinShader);
                    newMat.SetColor("_Tint", skinColours[selectedSkinIndex]); // Skin color for other slots
                }

                normalArms[i] = newMat;
            }
            armsRenderer.materials = normalArms;
            //LEG
            for (int i = 0; i < normalLeg.Length; i++)
            {
                if (i == 0)
                {
                    normalLeg[i] = skinShader;
                    normalLeg[i].SetColor("_Tint", skinColours[selectedSkinIndex]);//Needed Lerp Causes Errors. This fixes.
                } // Skin color for other slots
                    if (i == 1)
                { normalLeg[i] = sockShader; }
                if (i == 2)
                { normalLeg[i] = shoeShader; }
                legsRenderer.materials = normalLeg;
            }
            SetSelectedHairColour(selectedHairColourIndex);
            SetSelectedTop(selectedTopIndex);
            SetSelectedBottom(selectedBottomIndex);
            SetSelectedSkin(selectedSkinIndex);
        }
        if (selectedSkinTypeIndex == 1)
        {
            headRenderer.material = transparentShader;//this is needed for some reason, do NOT remove as uneeded as this looks.

            Material[] hatRenderers = new Material[hatsGameObjects.Length];
            Material[] ghostHair = new Material[hairRenderers.Length];
            Material[] ghostHead = new Material[headRenderer.materials.Length];
            Material[] ghostArms = new Material[armsRenderer.materials.Length];
            Material[] ghostBody = new Material[bodyRenderer.materials.Length];
            Material[] ghostLeg = new Material[legsRenderer.materials.Length];
            //HATS
            //Was it worth it? Hours of pain just because of wanting dumb customisation.
            foreach (GameObject hat in hatsGameObjects)
            {
                if (hat.GetComponent<SkinnedMeshRenderer>() == null)
                {
                    hat.AddComponent<SkinnedMeshRenderer>();
                }
                SkinnedMeshRenderer hatMesh = hat.GetComponent<SkinnedMeshRenderer>();
                Material[] hh = new Material[hatMesh.materials.Length]; for (int i = 0; i < hh.Length; i++) { hh[i] = transparentShader; }
                hatMesh.materials = hh;
            }
            foreach (GameObject accessory in accessoryGameObjects)
            {
                if (accessory.GetComponent<SkinnedMeshRenderer>() == null)
                {
                    accessory.AddComponent<SkinnedMeshRenderer>();
                }
                SkinnedMeshRenderer accessoryMesh = accessory.GetComponent<SkinnedMeshRenderer>();
                Material[] ah = new Material[accessoryMesh.materials.Length]; for (int i = 0; i < ah.Length; i++) { ah[i] = transparentShader; }
                accessoryMesh.materials = ah;
            }
            //HAIR
            foreach (SkinnedMeshRenderer mat in hairRenderers)
            {
                Material[] gh = new Material[mat.materials.Length]; for (int i = 0; i < gh.Length; i++) { gh[i] = transparentShader; }
                mat.materials = gh;
            }
            //HEAD
            for (int i = 0; i < ghostHead.Length; i++)
            {
                if (i == 0) { ghostHead[i] = transparentShader; }
                headRenderer.materials[0] = ghostHead[0];
            }
            //BODY
            for (int i = 0; i < ghostBody.Length; i++)
            {
                { ghostBody[i] = transparentShader; }
                bodyRenderer.materials = ghostBody;
            }
            //ARM
            for (int i = 0; i < ghostArms.Length; i++)
            {
                { ghostArms[i] = transparentShader; }
                armsRenderer.materials = ghostArms;
            }
            //LEG
            for (int i = 0; i < ghostLeg.Length; i++)
            {
                { ghostLeg[i] = transparentShader; }
                legsRenderer.materials = ghostLeg;
            }
            //SetSelectedHairColour(selectedHairColourIndex);
            //SetSelectedTop(selectedTopIndex);
            //SetSelectedBottom(selectedBottomIndex);
            //SetSelectedSkin(selectedSkinIndex);
        }
    }

    public void SetRace(int index) 
    {
        selectedRaceIndex = (byte)index;
        //selectedRaceIcon = raceIcons[selectedRaceIndex];
        if (selectedRaceIndex == 0)
        {
            string raceName = RaceNames.Human.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(233, 150, 122, 255);
            StartingHP = 10;    //normal
            StartingDamage = 5; //normal
            StartingDef = 2;    //normal
            StartingSpeed = 3;  //normal
            StartingAcc = 5;    //normal
            StartingEvasion = 3;//normal
            RaceNick = "man / woman";
            StartingPerkName = "Local Hero";    //Very small chance to scare away an enemy, gain the rarest drop, and the exp (does not work on bosses).
            RaceDescription = 
                "The basic choice. Not a cool amazing custom race made by the dev, but rather the choice made by people who care more about stats or speedrunners.";
        }
        if (selectedRaceIndex == 1)
        {
            string raceName = RaceNames.Demon.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(151, 123, 234, 255);
            StartingHP = 12;    //high
            StartingDamage = 6; //high
            StartingDef = 2;    //normal
            StartingSpeed = 2;  //low
            StartingAcc = 4;    //low
            StartingEvasion = 3;//normal
            RaceNick = "vile creature";
            StartingPerkName = "Aggressive Stance"; //Small chance to get an extra attack in.
            RaceDescription =
                "From hell. Each demon has its own lord that feeds on freshly wiped souls. Elves have come to learn of at least 7 of these lords, but nothing is known on how these " +
                "creatures come into existence.";
        }
        if (selectedRaceIndex == 2)
        {
            string raceName = RaceNames.Angel.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(255, 255, 204, 255);
            StartingHP = 14;    //highest
            StartingDamage = 4; //low
            StartingDef = 2;    //normal
            StartingSpeed = 3;  //normal
            StartingAcc = 6;    //high
            StartingEvasion = 1;//lowest
            RaceNick = "holy spirit";
            StartingPerkName = "Healing Presence";  //Heal everyone in the party by a very small amount passively.
            RaceDescription =
                "Holy creature. Not many people get to see one of these in life as they normally come to lead a person onto passing times.";
        }
        if (selectedRaceIndex == 3)
        {
            string raceName = RaceNames.Elf.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(255, 255, 128, 255);
            StartingHP = 9;     //lower
            StartingDamage = 5; //normal
            StartingDef = 1;    //lowest
            StartingSpeed = 4;  //high
            StartingAcc = 7;    //highest
            StartingEvasion = 4;//high
            RaceNick = "archer";
            StartingPerkName = "Swift shot";   //Chance to hit the enemy first even if slower.
            RaceDescription =
                "From the wild. Most elves are archers known for extreme accuaracy. Elves live in the dark woods where they train, hunt, and avoid being hunted for their ears. They also " +
                "pride themselves on their knowledge and collect old tomes from long ago.";
        }
        if (selectedRaceIndex == 4)
        {
            string raceName = RaceNames.Merling.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(77, 195, 255, 255); 
            StartingHP = 12;    //high
            StartingDamage = 7; //highest
            StartingDef = 3;    //high
            StartingSpeed = 3;  //normal
            StartingAcc = 4;    //low
            StartingEvasion = 1;//lowest
            RaceNick = "mer-person";
            StartingPerkName = "Rainy Start";  //Cause the battlefield to start of rainy, boosting the attack. 
            RaceDescription =
                "Fish people. Due to strong scales, sharp claws, and the ability to change weather these creatures are fearsome. Some say these merlings were born in Atlantis.";
        }
        if (selectedRaceIndex == 5)
        {
            string raceName = RaceNames.Dwarf.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(255, 153, 51, 255);
            StartingHP = 13;    //highest
            StartingDamage = 6; //high
            StartingDef = 3;    //high
            StartingSpeed = 1;  //lowest
            StartingAcc = 5;    //normal
            StartingEvasion = 2; //low
            RaceNick = "little one";
            StartingPerkName = "Dwarf Armor";  //Chance to block an attack, no matter the acc, dmg, or speed.
            RaceDescription =
                "Short people. These little monsters were born underground. They are a people of great strength and greater attitudes.";
        }
        if (selectedRaceIndex == 6)
        {
            string raceName = RaceNames.Goblin.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(0, 153, 0, 255);
            StartingHP = 7;     //low
            StartingDamage = 6; //high
            StartingDef = 1;    //lowest
            StartingSpeed = 4;  //highest
            StartingAcc = 5;    //normal
            StartingEvasion = 4;//high
            RaceNick = "green menace";
            StartingPerkName = "Green as can be";   //Gain an extra gold or two from defeating enemies.
            RaceDescription =
                "Green machines. Goblins are seen as very aggressive non-verbal creatures, however they can speak and interact just like anyone else. They are also the most hunted " +
                "race by humans as their ears sell for a huge profit.";
        }
        if (selectedRaceIndex == 7)
        {
            string raceName = RaceNames.Vampire.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = new Color32(242, 179, 255, 255);
            StartingHP = 15;    //highest
            StartingDamage = 4; //low
            StartingDef = 2;    //normal
            StartingSpeed= 2;   //low
            StartingAcc = 5;    //normal
            StartingEvasion = 4;//high
            RaceNick = "blood sucker";
            StartingPerkName = "Blood Healing"; //Heal self everytime you attack by a small percent.(can stack)
            RaceDescription =
                "Leeches. Lords of darkness. Vampires are a horrifying race that started off of a horrible mistake that allowed a demon to infect humans. As of now, humans are the " +
                "only known infected race.";
        }
        if (selectedRaceIndex == 8)
        {
            string raceName = RaceNames.Ghost.ToString();

            SelectedRace = raceName;
            SelectedRaceColor = Color.white;
            StartingHP = 7;     //lowest
            StartingDamage = 5; //normal
            StartingDef = 2;    //normal
            StartingSpeed = 4;  //high
            StartingAcc = 4;    //low
            StartingEvasion= 5; //highest
            RaceNick = "spirit";
            StartingPerkName = "Vanished";  //Choose what fights you wish to fight and not be forced into combat. Choose when you want to abandon them as well.
            RaceDescription =
                "Already dead. These spirits were never saved by an angel or lured by a demon. Often times ghosts are created through tragedy. Now this entity is stuck forever in the mortal " +
                "realm for eternity.";
        }
    }

    public void SelectLegType(int index)
    {
        selectedLegTypeIndex = (byte)index;
        
        if(selectedLegTypeIndex == 0)
        {
            legsRenderer.enabled = true;

            ghostLegs.SetActive(false);
            animator.SetFloat("MoveSpeed", 1);//Walk normal speed
        }
        if (selectedLegTypeIndex == 1)
        {
            legsRenderer.enabled = false;
            
            Material[] ghostLeg = new Material[legsRenderer.materials.Length];

            ghostLegs.SetActive(true);
            //LEG
            for (int i = 0; i < ghostLeg.Length; i++)
            {
                { ghostLeg[i] = transparentShader; }
                legsRenderer.materials = ghostLeg;
                
            }
            animator.SetFloat("MoveSpeed", 0.2f);//Ghost has slower move, this is just the look as ghosts move faster than most creatures!
        }
 
    }


    public void SetScale(int index)
    {
        selectedCharacterScaleIndex = (byte)index;
        if (selectedCharacterScaleIndex <= 0) selectedCharacterScaleIndex = 1;

        float scaleRate = 0.005f;
        float scaleFactor = 1.0f - (selectedCharacterScaleIndex * scaleRate);
        scaleFactor = Mathf.Clamp(scaleFactor, 0.1f, 1.0f);

        Vector3 targetScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
        StopAllCoroutines(); // Optional: prevent overlapping scale lerps
        StartCoroutine(LerpScale(Character.transform, Character.transform.localScale, targetScale, 0.5f));
    }
    IEnumerator LerpScale(Transform target, Vector3 startScale, Vector3 endScale, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            yield return null;
        }
        target.localScale = endScale;
    }
    private Coroutine shirtIconScaleCoroutine;

    public void ShirtIcon(int index)
    {
        selectedShirtIconIndex = (byte)index;

        if (selectedShirtIconIndex <= 0)
        {
            shirtIcon.SetActive(false);
            return;
        }

        shirtIcon.SetActive(true);
        iconRenderer.material.SetTexture("_Overlay", shirtIconTexture[selectedShirtIconIndex]);

        if (shirtIconScaleCoroutine != null)
            StopCoroutine(shirtIconScaleCoroutine);

        shirtIconScaleCoroutine = StartCoroutine(PunchScale(shirtIcon.transform, 1.2f, 0.2f)); // 20% bigger, 0.2s duration
    }

    private IEnumerator PunchScale(Transform target, float scaleMultiplier, float duration)
    {
        // Always reset to original scale before starting
        Vector3 originalScale = Vector3.one; // Assuming default scale is (1,1,1)
        target.localScale = originalScale;

        Vector3 targetScale = originalScale * scaleMultiplier;
        float halfDuration = duration / 2f;
        float time = 0f;

        // Scale up
        while (time < halfDuration)
        {
            time += Time.deltaTime;
            float t = time / halfDuration;
            target.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        // Scale down
        time = 0f;
        while (time < halfDuration)
        {
            time += Time.deltaTime;
            float t = time / halfDuration;
            target.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        target.localScale = originalScale;
    }

    private Coroutine shirtIconLerpCoroutine;

    public void ShirtIconColor(int index)
    {
        selectedShirtIconColorIndex = (byte)index;
        Color targetColor = topColours[selectedShirtIconColorIndex];

        // Stop any ongoing lerp
        if (shirtIconLerpCoroutine != null)
            StopCoroutine(shirtIconLerpCoroutine);

        shirtIconLerpCoroutine = StartCoroutine(LerpShirtIconColor(targetColor, 0.3f)); // 0.3s duration
        
        // add an extra pop
        if (shirtIconScaleCoroutine != null)
            StopCoroutine(shirtIconScaleCoroutine);

        shirtIconScaleCoroutine = StartCoroutine(PunchScale(shirtIcon.transform, 1.2f, 0.2f)); // 20% bigger, 0.2s duration
    }

    private IEnumerator LerpShirtIconColor(Color targetColor, float duration)
    {
        Material mat = iconRenderer.material;
        Color startColor = mat.GetColor("_Tint");
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            mat.SetColor("_Tint", Color.Lerp(startColor, targetColor, time / duration));
            yield return null;
        }

        mat.SetColor("_Tint", targetColor); // Ensure final color is exact
    }

    //public void SetSelectedEye(int index)
    //{
    //    selectedEyeIndex = (byte)index;
    //    headRenderer.materials[1].SetTexture("_Overlay", eyeTextures[selectedEyeIndex]);
    //}

    //public void GetSelectedEye()
    //{
    //    headRenderer.materials[1].SetTexture("_Overlay", eyeTextures[selectedEyeIndex]);
    //}

    #endregion

    public void SetLocalValues()
    {


        LocalData.visualData.legType = selectedLegTypeIndex;

        LocalData.visualData.skinType = selectedSkinTypeIndex;
        LocalData.visualData.skinColor = selectedSkinIndex;
       

        LocalData.visualData.topColor = selectedTopIndex;
        LocalData.visualData.bottomColor = selectedBottomIndex;
        LocalData.visualData.hairColor = selectedHairColourIndex;

        LocalData.visualData.accessory = selectedAccessoryIndex;
        LocalData.visualData.hairStyle = selectedHairIndex;
        LocalData.visualData.hat = selectedHatIndex;

        LocalData.visualData.horn = selectedHornIndex;
        LocalData.visualData.tail = selectedTailIndex ;

        LocalData.visualData.teeth = selectedTeethIndex;


        LocalData.visualData.earType = selectedEarIndex;
        LocalData.visualData.characterScale = selectedCharacterScaleIndex;

        LocalData.visualData.icon = selectedShirtIconIndex;
        LocalData.visualData.iconColor = selectedShirtIconColorIndex;

        LocalData.visualData.eyeColor = selectedEyeColorIndex;
        LocalData.visualData.mouth = selectedMouthIndex;

        LocalData.visualData.race = selectedRaceIndex;

       // LocalData.visualData.eye = selectedEyeIndex;    
    }

    public void ApplyValues(VisualData data)
    {
        SetSkinType(data.skinType);//This needs to be set before ANY skin color altering materials. Otherwise it will be defualt color for the MATs.

        if (data.skinType != 1)//temp block bc ghost color is temp disabled
        {
            ShirtIcon(data.icon);
            ShirtIconColor(data.iconColor);
            SetSelectedSkin(data.skinColor);
            SetSelectedTop(data.topColor);
            SetSelectedBottom(data.bottomColor);
            SetSelectedHairColour(data.hairColor);
            SetSelectedEar(data.earType);
            SetSelectedEyeColour(data.eyeColor);
        }
        SetSelectedAccessory(data.accessory);
        SetSelectedHair(data.hairStyle);
        SetSelectedHat(data.hat);

        SetSelectedHorn(data.horn);
        SetSelectedTail(data.tail);

        SetSelectedTeeth(data.teeth);

        SelectLegType(data.legType);

        SetScale(data.characterScale);

        SetMouth(data.mouth);

        SetRace(data.race);


        // SetSelectedEye(data.eye);

    }


}

public struct VisualData : INetworkStruct
{
    public byte skinColor;
    public byte topColor;
    public byte bottomColor;
    public byte hairColor;
    public byte eyeColor;

    public byte icon;
    public byte iconColor;

    public byte hairStyle;
    public byte hat;
    public byte accessory;

    public byte horn;
    public byte tail;
    public byte teeth;

    public byte legType;
    public byte skinType;
    public byte earType;
    public byte characterScale;
    public byte mouth;
    public byte race;
  //  public byte eye;
}

public enum RaceNames
{
    Human, Elf, Dwarf, Vampire, Ghost, Merling, Goblin, Angel, Demon
}