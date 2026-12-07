using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Настройки анимации")]
    public CanvasGroup fadeCanvasGroup; // Сюда перетащим нашу черную панель
    public float fadeDuration = 1.0f;   // Длительность анимации в секундах

    private void Start()
    {
        // При запуске сцены экран плавно проявляется из черноты
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 1f;
            StartCoroutine(Fade(0f));
        }
    }

    // Этот метод мы привяжем к кнопке "ИГРАТЬ"
    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        // Блокируем повторные нажатия во время перехода
        fadeCanvasGroup.blocksRaycasts = true;

        // Плавно затемняем экран
        yield return StartCoroutine(Fade(1f));

        // Загружаем новую сцену
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeCanvasGroup.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }
}
