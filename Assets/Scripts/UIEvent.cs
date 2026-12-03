using System;
using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum MenuState
{
    Top,
    Fight,
    Magic,
    Action
}

public class UIEvent : MonoBehaviour
{
    // References
    [SerializeField] PlayerController PlyrCtrl;
    [SerializeField] TextMeshProUGUI textBox;
    [SerializeField] GameObject textBoxGroup;
    [SerializeField] GameObject menuControl;
    [SerializeField] public GameObject lockUI;
    [SerializeField] GameObject lockSlots;
    [SerializeField] GameObject sliderBox;
    [SerializeField] GameObject radialMenu;
    //[SerializeField] Slider HPImageRef;
    //[SerializeField] Slider MPImageRef;
    [SerializeField] Image HPImageRef;
    [SerializeField] Image MPImageRef;

    // Fields
    public GameObject targetObject;
    public Transform[] buttonTransforms;
    public MenuState category;
    public int choice;
    public bool inCombat;
    public bool targetEnemy;
    private Button[] buttonList;

    // Menu SFX
    [SerializeField] AudioClip fightSFX;
    [SerializeField] AudioClip fireSFX;
    [SerializeField] AudioClip windSFX;
    [SerializeField] AudioClip lightSFX;

    // Other menu choices
    [SerializeField] AudioClip infoSFX;
    [SerializeField] AudioClip talkSFX;
    [SerializeField] AudioClip actSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        category = MenuState.Top;
        lockUI.SetActive(false);
        textBoxGroup.SetActive(false);
        choice = 4;
        inCombat = false;
        targetEnemy = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (textBoxGroup.active)
        {
            textBoxGroup.SetActive(!Input.anyKey);
        }

        if (targetObject != null)
        {
            targetEnemy = targetObject.tag == "Enemy" || targetObject.tag == "Rat" || targetObject.tag == "Infected";
        }

        sliderBox.SetActive(inCombat && targetEnemy && targetObject != null);

        if (targetObject != null && targetEnemy)
        {
            switch(targetObject.tag)
            {
                case "Rat":
                    targetObject.GetComponent<Rat>().HPImage = HPImageRef;
                    targetObject.GetComponent<Rat>().MPImage = MPImageRef;
                    break;

                case "Infected":
                    targetObject.GetComponent<Infected>().HPImage = HPImageRef;
                    targetObject.GetComponent<Infected>().MPImage = MPImageRef;
                    break;

                default:
                    break;
            }

            inCombat = (Vector3.Distance(
                PlyrCtrl.gameObject.GetComponent<Transform>().position, 
                targetObject.GetComponent<Transform>().position) <= 1.5f); // inCombat is true if the distance between the player and target is 1.0f unit
        }
    }

    #region MenuButtons

    public void SetMenu()
    {
        buttonList = radialMenu.GetComponentsInChildren<Button>();
        // Fight, Fire, Wind, Light, Info, Talk, Act(?)

        if (targetObject)
        {
            switch (targetObject.tag)
            {
                case "Interactable":
                    buttonList[0].interactable = true;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = true;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "NPC":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "Enemy":
                    buttonList[0].interactable = true;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = true;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(true);
                    break;

                case "Tree":
                    buttonList[0].interactable = true;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "Rat":
                    buttonList[0].interactable = true;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = true;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(true);
                    break;

                case "Totem":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "Pillar":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = true;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "Lock":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = !targetObject.GetComponent<Lock>().lockSolved;
                    sliderBox.SetActive(false);
                    break;

                case "MovingBox":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = !targetObject.GetComponent<MovingBox>().puzzleManager.solved;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;

                case "BoxResetter":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = !targetObject.GetComponent<BoxResetter>().puzzleManager.solved;
                    sliderBox.SetActive(false);
                    break;

                case "Infected":
                    buttonList[0].interactable = true;
                    buttonList[1].interactable = true;
                    buttonList[2].interactable = true;
                    buttonList[3].interactable = true;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(true);
                    break;

                case "WinStatue":
                    buttonList[0].interactable = false;
                    buttonList[1].interactable = false;
                    buttonList[2].interactable = false;
                    buttonList[3].interactable = false;
                    buttonList[4].interactable = true;
                    buttonList[5].interactable = true;
                    buttonList[6].interactable = true;
                    sliderBox.SetActive(false);
                    break;
            }
        }
        else
        {
            UpdateText("There's nothing there?");
        }
    }

    // Calls for the results depending on object tab
    public void CallForResult()
    {
        buttonList = radialMenu.GetComponentsInChildren<Button>();
        // Fight, Fire, Wind, Light, Info, Talk, Act(?)

        if (targetObject)
        {
            textBoxGroup.SetActive(true);

            switch (targetObject.tag)
            {
                
                case "Interactable":
                    targetObject.GetComponent<Interactable>().ReturnResult(category, choice);
                    break;

                case "NPC":
                    targetObject.GetComponent<NPC>().ReturnResult(category, choice);
                    break;

                case "Enemy":
                    targetObject.GetComponent<Enemy>().ReturnResult(category, choice);
                    break;

                case "Tree":
                    targetObject.GetComponent<Tree>().ReturnResult(category, choice);
                    break;

                case "Rat":
                    targetObject.GetComponent<Rat>().ReturnResult(category, choice);
                    break;

                case "Totem":
                    targetObject.GetComponent<Totem>().ReturnResult(category, choice);
                    break;

                case "Pillar":
                    targetObject.GetComponent<Pillar>().ReturnResult(category, choice);
                    break;

                case "Lock":
                    targetObject.GetComponent<Lock>().ReturnResult(category, choice);
                    break;

                case "MovingBox":
                    targetObject.GetComponent<MovingBox>().ReturnResult(category, choice);
                    break;

                case "BoxResetter":
                    targetObject.GetComponent<BoxResetter>().ReturnResult(category, choice);
                    break;

                case "Infected":
                    targetObject.GetComponent<Infected>().ReturnResult(category, choice);
                    break;

                case "WinStatue":
                    targetObject.GetComponent<WinStatue>().ReturnResult(category, choice);
                    break;
            }
        }
        else
        {
            UpdateText("There's nothing there?");
        }
    }
#endregion

    #region StatMethods
    // Stat-related Methods
    public int DealDamage(string enemy, MenuState category, int choice)
    {    
        int rolledDamage = UnityEngine.Random.Range(PlyrCtrl.DMG - PlyrCtrl.DMGVar, PlyrCtrl.DMG + PlyrCtrl.DMGVar + 1); // Rolls a random value for damage

        if (category == MenuState.Magic)
        {
            if (PlyrCtrl.MP > 0)
            {
                switch(choice)
                {
                    case 1: // Fire
                        if (enemy == "rat")
                        {
                            rolledDamage = (int)(rolledDamage * 2);
                        }
                        else
                        {
                            rolledDamage = (int)(rolledDamage * 1.5);
                        }

                        //SFXManager.Instance.PlaySFX(fireSFX);
                        Debug.Log("working");
                        SpendMana(2);
                        break;

                    case 2: // Wind
                        rolledDamage = (int)(rolledDamage * 1.5);
                       // SFXManager.Instance.PlaySFX(windSFX);
                        Debug.Log("working");
                        SpendMana(1);
                        break;

                    case 3: // Light
                        if (enemy == "infected")
                        {
                            rolledDamage = (int)(rolledDamage * 2);
                        }
                        else
                        {
                            rolledDamage = (int)(rolledDamage * 1.5);
                        }

                       // SFXManager.Instance.PlaySFX(lightSFX);
                        Debug.Log("working");
                        SpendMana(2);
                        break;
                }
                rolledDamage *= 2;
                SpendMana(2);
            }
            else
            {
                if (PlyrCtrl.MP == 0)
                {
                    return 0;
                }
            }
        }

            return rolledDamage;
    }

    public void PlayChoiceSFX(MenuState category, int choice)
    {
        switch (category)
        {
            case MenuState.Fight:
                Debug.Log("working");
                SFXManager.Instance.PlaySFX(fightSFX);
                break;

            case MenuState.Magic:
                if (PlyrCtrl.MP <= 0)
                {
                    return;
                }

                switch (choice)
                {
                    case 1: // Fire
                        SFXManager.Instance.PlaySFX(fireSFX);
                        Debug.Log("working");
                        break;

                    case 2: // Wind
                        SFXManager.Instance.PlaySFX(windSFX);
                        Debug.Log("working");
                        break;

                    case 3: // Light
                        SFXManager.Instance.PlaySFX(lightSFX);
                        Debug.Log("working");
                        break;
                }
                break;

            case MenuState.Action:
                switch (choice)
                {
                    case 1:
                        SFXManager.Instance.PlaySFX(infoSFX);
                        Debug.Log("working");
                        break;

                    case 2:
                        SFXManager.Instance.PlaySFX(talkSFX);
                        Debug.Log("working");
                        break;

                    case 3:
                        SFXManager.Instance.PlaySFX(actSFX);
                        Debug.Log("working");
                        break;
                }
                break;
        }
    }

    public void TakeDamage(int damage)
    {
        PlyrCtrl.TakeDamageSFX(damage);
    }

    public void SpendMana(int mana)
    {
        PlyrCtrl.MP -= mana;
    }

    public void Restore(int health, int mana)
    {
        PlyrCtrl.HP += health;
        if (PlyrCtrl.HP > PlyrCtrl.MaxHP)
        {
            PlyrCtrl.HP = PlyrCtrl.MaxHP;
        }

        PlyrCtrl.MP += mana;
        if (PlyrCtrl.MP > PlyrCtrl.MaxMP)
        {
            PlyrCtrl.MP = PlyrCtrl.MaxMP;
        }
    }

    // Update text
    public void UpdateText(string newText)
    {
        textBox.text = newText;
    }

    // Extend text
    public void ExtendText(string moreText)
    {
        textBox.text += moreText;
    }
    #endregion

    #region LockUI
    /// <summary>
    /// Switches between showing lock and showing menu
    /// </summary>
    public void ToggleLock()
    {
        if (!lockUI.activeSelf)
        {
            lockUI.SetActive(true);
            menuControl.SetActive(false);
            ChangeTextColor();
        }
        else
        {
            lockUI.SetActive(false);
            menuControl.SetActive(true);
            category = MenuState.Top;
        }
    }

    public void ChangeTextColor()
    {
        string solution = targetObject.GetComponent<Lock>().solutionCode;
        Debug.Log("Changing color to solution " + solution);

        TextMeshProUGUI[] textList = lockSlots.GetComponentsInChildren<TextMeshProUGUI>();

        for (int i = 0; i < 3; i++)
        {
            textList[3*i].color = DetermineColor(solution[i].ToString());
            Debug.Log("Color changed for slot " + i);
        }
    }

    Color32 DetermineColor(string code)
    {
        switch(code)
        {
            case "1":
                return new Color32(0, 255, 0, 255);

            case "2":
                return new Color32(255, 255, 0, 255);

            case "3":
                return new Color32(166, 0, 255, 255);

            case "4":
                return new Color32(255, 153, 17, 255);

            case "5": 
                return new Color32(255, 0, 166, 255);

            case "6":
                return new Color32(255, 0, 0, 255);

            case "7":
                return new Color32(0, 0, 255, 255);

            case "8":
                return new Color32(0, 255, 255, 255);

            default:
                return new Color32(255, 255, 255, 255);
        }
    }
    #endregion
}