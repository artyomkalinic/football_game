using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    [SerializeField] private TextMeshProUGUI bonusPopupText;
    [SerializeField] private float popupDuration = 2f;
    [SerializeField] private AnimationCurve popupCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Combo Display")]
    [SerializeField] private GameObject comboPanel;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private Image comboFillBar;
    
    [Header("Instructions")]
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private TextMeshProUGUI instructionsText;
    
    private float popupTimer;
    private Vector3 popupStartPos;
    
    private void Start()
    {
        SetupInstructions();
        
        if (bonusPopupText != null)
        {
            popupStartPos = bonusPopupText.transform.position;
            bonusPopupText.gameObject.SetActive(false);
        }
    }
    
    private void Update()
    {
        UpdatePopup();
        
        if (Input.GetKeyDown(KeyCode.H))
        {
            ToggleInstructions();
        }
    }
    
    private void SetupInstructions()
    {
        if (instructionsText != null)
        {
            instructionsText.text = 
                "<b>CONTROLS</b>\n" +
                "WASD - Move\n" +
                "SPACE - Kick\n" +
                "L - Pass to Player2\n" +
                "1 - Normal Kick\n" +
                "2 - Curved Kick\n" +
                "3 - Heavy Kick\n" +
                "H - Toggle Help\n\n" +
                "<b>SCORING BONUSES</b>\n" +
                "Curved Shot: +50%\n" +
                "Power Shot: +30%\n" +
                "Wall Bounce: +20%\n" +
                "Slow Zone: +30%\n" +
                "Combo: +20% per condition\n\n" +
                "<b>FIELD ZONES</b>\n" +
                "<color=cyan>Cyan</color> - Low Friction\n" +
                "<color=yellow>Yellow</color> - High Friction\n" +
                "<color=magenta>Magenta</color> - Slow Zone\n" +
                "<color=green>Green</color> - Bounce Zone";
        }
    }
    
    public void ShowBonusPopup(string message)
    {
        if (bonusPopupText != null)
        {
            bonusPopupText.text = message;
            bonusPopupText.gameObject.SetActive(true);
            popupTimer = 0;
        }
    }
    
    private void UpdatePopup()
    {
        if (bonusPopupText == null || !bonusPopupText.gameObject.activeSelf) return;
        
        popupTimer += Time.deltaTime;
        
        if (popupTimer >= popupDuration)
        {
            bonusPopupText.gameObject.SetActive(false);
            bonusPopupText.transform.position = popupStartPos;
        }
        else
        {
            float t = popupTimer / popupDuration;
            float curveValue = popupCurve.Evaluate(t);
            
            Vector3 offset = Vector3.up * curveValue * 50f;
            bonusPopupText.transform.position = popupStartPos + offset;
            
            Color color = bonusPopupText.color;
            color.a = 1f - t;
            bonusPopupText.color = color;
        }
    }
    
    public void ShowCombo(int comboCount)
    {
        if (comboPanel != null && comboText != null)
        {
            comboPanel.SetActive(true);
            comboText.text = $"COMBO x{comboCount}!";
        }
    }
    
    public void HideCombo()
    {
        if (comboPanel != null)
        {
            comboPanel.SetActive(false);
        }
    }
    
    public void ToggleInstructions()
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
        }
    }
}
