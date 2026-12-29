using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    //----------------------------------------------
    //Controle la logique du main menu, UI logic,...
    //----------------------------------------------
    [SerializeField] private Color m_normalColor;
    [SerializeField] private Color m_pressedColor;
    [SerializeField] private Color m_highlightedColor;
    [SerializeField] private Color m_selectedColor;
    [Space(5)]
    [SerializeField] private Color m_textcolor;
    private Color m_initialColor;
    public void SetColorButtonSelected(Button selfButton)
    {
        ColorBlock colors = selfButton.colors;


        colors.normalColor = m_normalColor;
        colors.highlightedColor = m_highlightedColor;
        colors.pressedColor = m_pressedColor;
        colors.selectedColor = m_selectedColor;

        
        TextMeshProUGUI text = selfButton.GetComponentInChildren<TextMeshProUGUI>();
        m_initialColor = text.color;
        text.color = m_textcolor;
    }

    public void ResetColor(Button selfButton)
    {
        TextMeshProUGUI text = selfButton.GetComponentInChildren<TextMeshProUGUI>();
        text.color = m_initialColor;
    }
}
