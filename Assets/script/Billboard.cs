using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Transform targetDice;
    public Vector3 offset = new Vector3(0f, 1.5f, 0f);
    public GameObject arrowLeft;
    public GameObject arrowRight;
    public GameObject arrowForward;
    public GameObject arrowBack;
    void Start()
    {
        // ゲーム開始時は矢印を隠しておく
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (targetDice != null)
        {
            transform.position = targetDice.position + offset;
        }
    }

    // クリックされたサイコロに矢印を移動させて表示する
    public void ShowAtDice(Transform dice, bool canLeft, bool canRight, bool canForward, bool canBack)
    {
        targetDice = dice;
        transform.position = dice.position + offset;

        if (arrowLeft != null) arrowLeft.SetActive(canLeft);
        if (arrowRight != null) arrowRight.SetActive(canRight);
        if (arrowForward != null) arrowForward.SetActive(canForward);
        if (arrowBack != null) arrowBack.SetActive(canBack);

        gameObject.SetActive(true);
    }

    // 矢印を隠す（移動したあとや何もない所を押した時用）
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnClickLeft()
    {
        if (targetDice != null) targetDice.GetComponent<saikoromove>()?.MoveLeft();
    }
    public void OnClickRight()
    {
        if (targetDice != null) targetDice.GetComponent<saikoromove>()?.Moveright();
    }
    public void OnClickForward()
    {
        if (targetDice != null) targetDice.GetComponent<saikoromove>()?.Moveforward();
    }
    public void OnClickBack()
    {
        if (targetDice != null) targetDice.GetComponent<saikoromove>()?.Moveback();
    }
}