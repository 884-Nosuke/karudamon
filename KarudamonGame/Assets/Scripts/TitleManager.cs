using UnityEngine;
using UnityEngine.SceneManagement; // シーンの切り替えに必要

// スタート画面のボタンの動きをまとめたスクリプト
public class TitleManager : MonoBehaviour
{
    // STARTを押したときに開くシーンの名前(Unityの画面から変えられる)
    public string gameSceneName = "SampleScene";

    // STARTボタンが押されたときに呼ばれる
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // QUITボタンが押されたときに呼ばれる
    public void QuitGame()
    {
#if UNITY_EDITOR
        // Unityで試しているときは、再生を止める
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 完成したゲームでは、ゲームを終了する
        Application.Quit();
#endif
    }
}
