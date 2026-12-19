using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    private bool isStarting = false;

    public void ClickStartButton()
    {
        if (isStarting) return; 
        isStarting = true;

     
        Invoke(nameof(LoadStage), 1.0f);
    }

    private void LoadStage()
    {
        SceneManager.LoadScene("Stage_00");
    }
}
