using UnityEngine;

public class WindowController : MonoBehaviour
{
    [Header("Окна для открытия")]
    [Tooltip("Перетащите сюда окна, которые должны ОТКРЫТЬСЯ при нажатии")]
    public GameObject[] windowsToOpen;

    [Header("Окна для закрытия")]
    [Tooltip("Перетащите сюда окна, которые должны ЗАКРЫТЬСЯ при нажатии")]
    public GameObject[] windowsToClose;

    // Этот метод нужно привязать к событию OnClick() у кнопки
    public void SwitchWindows()
    {
        // Открываем все указанные окна
        foreach (GameObject window in windowsToOpen)
        {
            if (window != null)
            {
                window.SetActive(true);
            }
        }

        // Закрываем все указанные окна
        foreach (GameObject window in windowsToClose)
        {
            if (window != null)
            {
                window.SetActive(false);
            }
        }
    }
}
