
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // キャラクターセレクト画面へ移動
    public void GoToCharacterSelect()
    {
        SceneManager.LoadScene("CharacterSelect");
    }

    // タイトル画面へ移動
    public void GoToTitle()
    {
        SceneManager.LoadScene("Title");
    }

}
