
using UnityEngine;

public class CharacterManager_2P : MonoBehaviour
{
    [SerializeField] private Countdown countdownScript;

    [Header("全キャラクターの登録")]
    public GameObject[] allCharacters = new GameObject[6];

    [Header("選択されたキャラクター")]
    public GameObject characterA;
    public GameObject characterB;

    [Header("選ばれなかったキャラクター")]
    public GameObject notbattle1;
    public GameObject notbattle2;
    public GameObject notbattle3;
    public GameObject notbattle4;

    private GameObject currentCharacter;

    void Start()
    {
        // 選択結果が2体あるか確認
        if (CharacterSelectData.player2Selections == null ||
            CharacterSelectData.player2Selections.Count < 2)
        {
            Debug.LogError("2Pのキャラクター選択データがありません！");
            return;
        }

        // Inspectorに登録した6体を取得
        int indexA = CharacterSelectData.player2Selections[0];
        int indexB = CharacterSelectData.player2Selections[1];

        // 登録数と選択番号を確認
        if (allCharacters.Length != 6 ||
            indexA < 0 || indexA >= 6 ||
            indexB < 0 || indexB >= 6 ||
            indexA == indexB)
        {
            Debug.LogError("2Pのキャラクター登録または選択番号に問題があります！");
            return;
        }

        // 選択した2体を設定
        characterA = allCharacters[indexA];
        characterB = allCharacters[indexB];

        // 選ばれなかった4体を設定
        GameObject[] remaining = new GameObject[4];
        int count = 0;

        for (int i = 0; i < 6; i++)
        {
            if (i != indexA && i != indexB)
            {
                remaining[count] = allCharacters[i];
                count++;
            }
        }

        notbattle1 = remaining[0];
        notbattle2 = remaining[1];
        notbattle3 = remaining[2];
        notbattle4 = remaining[3];

        // 全員を非表示
        foreach (GameObject character in allCharacters)
        {
            if (character != null)
            {
                character.SetActive(false);
            }
        }

        // 最初のキャラクターだけ表示
        characterA.SetActive(true);
        characterB.SetActive(false);

        currentCharacter = characterA;

        Debug.Log("2Pキャラクター設定完了！");
    }

    void Update()
    {
        if (currentCharacter == null) return;

        if (countdownScript != null && !countdownScript.isGameActive)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.RightControl))
        {
            SwitchCharacter();
            Debug.Log("2Pキャラクター変更");
        }
    }

    void SwitchCharacter()
    {
        if (currentCharacter == characterA)
        {
            characterB.transform.position = characterA.transform.position;
            characterB.transform.rotation = characterA.transform.rotation;

            characterA.SetActive(false);
            characterB.SetActive(true);

            currentCharacter = characterB;
        }
        else
        {
            characterA.transform.position = characterB.transform.position;
            characterA.transform.rotation = characterB.transform.rotation;

            characterB.SetActive(false);
            characterA.SetActive(true);

            currentCharacter = characterA;
        }
    }
}
