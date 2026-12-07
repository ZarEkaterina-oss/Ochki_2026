using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void ExitApplication()
    {
        // Выведет сообщение в консоль Unity, чтобы вы убедились, что клик сработал
        Debug.Log("Выход из игры...");

        // Закрывает готовую игру (.exe / .apk)
        Application.Quit();

        // Останавливает режим тестирования прямо в редакторе Unity
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
