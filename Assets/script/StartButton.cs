using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    public Image glowImage;
    public float speed = 1.5f;
    public AudioSource audioSource; // 音を鳴らすスピーカー
    public AudioClip clickSE;       // 押したときの効果音

    private bool isPressed = false;
    private Button AButton;

    private void Start()
    {
        AButton = GetComponent<Button>();
    }
    void Update()
    {
        if (glowImage != null)
        {
            Color color = glowImage.color;

            float time = Time.time * speed;
            float wave = Mathf.Sin(time);
            float t = (wave + 1f) / 2f;

            color.a = Mathf.Lerp(0.3f, 1f, t);
            glowImage.color = color;
        }

        if (Gamepad.current != null)
        {
            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
            {
                AButton.onClick.Invoke();
            }
        }
    }
    // SEを鳴らす関数
   
    public void PlayClickSE()
    {
        if (isPressed) return; 
        isPressed = true;

       
        if (AButton != null)
        {
            AButton.interactable = false;
        }

        if (audioSource != null && clickSE != null)
        {
            audioSource.PlayOneShot(clickSE);
        }

        enabled = false;
    }
}
