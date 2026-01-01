using UnityEngine;
using UnityEngine.UI;

public class CharSelection : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] GameObject dinoSprite;
    [SerializeField] GameObject frogSprite;

    [SerializeField] Button dinoButton;
    [SerializeField] Button frogButton;
    [SerializeField] Button okButton;

    public enum CharacterType { None, Dino, Frog }
    [SerializeField]
    CharacterType selectedCharacter =CharacterType.None;
    void Start()
    {
        Time.timeScale = 0;
        scoreCanvas.SetActive(false);

        dinoButton.onClick.AddListener(ChooseDino);
        frogButton.onClick.AddListener(ChooseFrog);
        okButton.onClick.AddListener(ConfirmSelection);
    }

    void ChooseDino()
    {
        selectedCharacter=CharacterType.Dino;
    }
    void ChooseFrog()
    {
        selectedCharacter=CharacterType.Frog;
    }
    void ConfirmSelection()
    {
        if (selectedCharacter == CharacterType.None)
        {
            return;
        }
        if(selectedCharacter == CharacterType.Dino)
        {
            dinoSprite.SetActive(true);
        }
        else if(selectedCharacter == CharacterType.Frog)
        {
            frogSprite.SetActive(true);
        }

        BeginGame();

    }   

    void BeginGame()
    {
        Time.timeScale = 1;
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);

    }

    

    
}
