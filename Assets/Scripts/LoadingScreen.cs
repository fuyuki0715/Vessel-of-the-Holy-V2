using UnityEngine;
using UnityEngine.UI;

public class LoadingBarTest : MonoBehaviour
{
    public Slider loadingBar;

    void Update()
    {
        loadingBar.value += Time.deltaTime * 0.2f;

        if (loadingBar.value >= 1f)
        {
            loadingBar.value = 0f;
        }
    }
}