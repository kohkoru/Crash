using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;

public class SceneController : MonoBehaviour
{
    [SerializeField]
    private UnityEvent onSceneStarded;
    [SerializeField]
    private Animator fade;
    [SerializeField]
    private string fadeOutAnimationName = "FadeOut";
    private bool isActived = false;
    private void Start()
    {
        onSceneStarded.Invoke();
    }
    public void GoToSceneWithFade(string sceneName)
    {
        if (isActived) return;
        isActived = true;
        StartCoroutine(LoadSceneWithFade(sceneName));
    }
    private IEnumerator LoadSceneWithFade(string sceneName)
    {
        fade.Play(fadeOutAnimationName, 0, 0f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(sceneName);
    }
}
