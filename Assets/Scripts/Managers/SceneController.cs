using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{

    [SerializeField] string sceneName;

    [SerializeField] GameObject blackCanvas;
    [SerializeField] Image blackImg;
    [SerializeField] float fadeOutDuration = 1f;

    private void OnEnable()
    {
        blackCanvas.SetActive(true);
        blackImg.DOFade(0, 2).OnComplete(() => blackCanvas.SetActive(false));
    }


    public void SetScene(string sceneName)
    {

        DOTween.KillAll();

        blackCanvas.SetActive(true);
        Time.timeScale = 1;

        blackImg.DOFade(1, fadeOutDuration).OnComplete(() => 
            { 
                //blackCanvas.SetActive(false);
                SceneManager.LoadScene(sceneName);




            }


        );

      


    }


    public void CloseGame()
    {

        Application.Quit();
    }



    private void OnDisable()
    {
        DOTween.KillAll();
    }

}
