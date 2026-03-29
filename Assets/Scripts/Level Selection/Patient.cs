using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using TMPro;
using UnityEngine.UI;

public class Patient : MonoBehaviour
{
    [Header("Cutscene Elements")]
    public PlayableDirector director;
    public PlayableAsset cutscene;

    [Header("XP Elements")]
    public float xpNeeded;
    public TextMeshProUGUI xpText;
    private PlayerHealth player;

    [Header("UI Elements")]
    private Canvas canvas;
    public Image popupBackground;
    public Sprite popupColorSprite;
    public Sprite popupGreySprite;
    public Button startButton;

    private bool criteriaMet;
    private bool isPlaying;

    private void Start()
    {
        canvas = GetComponentInChildren<Canvas>();
        director = director.GetComponent<PlayableDirector>();

        popupBackground = popupBackground.GetComponent<Image>();
        xpText = xpText.GetComponent<TextMeshProUGUI>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
        startButton =  startButton.GetComponent<Button>();

        canvas.enabled = false;
        isPlaying = false;
    }

    private void Update()
    {
        criteriaMet = player.currentXp >= xpNeeded;
        xpText.text = player.currentXp + " / " + xpNeeded;

        ChangeUIBasedOnXP();
    }

    private void ChangeUIBasedOnXP()
    {
        if(criteriaMet)
        {
            //popup in color
            popupBackground.sprite = popupColorSprite;
            xpText.color = new Color(253 / 255.0f, 181 / 255.0f, 92 / 255.0f);

            startButton.interactable = true;
            startButton.GetComponent<Image>().color = new Color(58 / 255.0f, 94 / 255.0f, 202 / 255.0f);
            startButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(253 / 255.0f, 181 / 255.0f, 92 / 255.0f);
        }
        else
        {
            //popup in black and white
            popupBackground.sprite = popupGreySprite;
            xpText.color = new Color(255 / 255.0f, 81 / 255.0f, 92 / 255.0f);

            startButton.interactable = false;
            startButton.GetComponent<Image>().color = new Color(111 / 255.0f, 111 / 255.0f, 111 / 255.0f);
            startButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255 / 255.0f, 255 / 255.0f, 255 / 255.0f);

        }
    }


    public void StartCutscene()
    {
        director.Play(cutscene);
        canvas.enabled = false;
        isPlaying = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && !isPlaying)
        {
            Debug.Log("Popup");
            canvas.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Popup");
            canvas.enabled = false;
        }
    }
}
