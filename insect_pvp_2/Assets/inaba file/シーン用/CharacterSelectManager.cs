
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("1P設定")]
    public RectTransform cursor1P;
    public RectTransform[] redPoints = new RectTransform[6];

    [Header("2P設定")]
    public RectTransform cursor2P;
    public RectTransform[] bluePoints = new RectTransform[6];

    [Header("決定マーク")]
    public RectTransform[] marks1P = new RectTransform[2];
    public RectTransform[] marks2P = new RectTransform[2];

    public Vector3 markOffset = new Vector3(25, 25, 0);

    [Header("シーン設定")]
    public string nextSceneName;

    // 現在選択している位置
    private int redIndex = 0;
    private int blueIndex = 0;

    // 選択した虫を記録
    public List<int> player1Selections = new List<int>();
    public List<int> player2Selections = new List<int>();

    private bool player1Finished = false;
    private bool player2Finished = false;

    void Start()
    {
        UpdateCursor1P();
        UpdateCursor2P();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1P操作
        if (!player1Finished)
        {
            // Aキーで右方向
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                redIndex = (redIndex + 1) % 6;
                UpdateCursor1P();
            }

            // Dキーで左方向
            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                redIndex = (redIndex + 5) % 6;
                UpdateCursor1P();
            }

            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Select1P();
            }
        }

        // 2P操作
        if (!player2Finished)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            {
                blueIndex = (blueIndex + 5) % 6;
                UpdateCursor2P();
            }

            if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            {
                blueIndex = (blueIndex + 1) % 6;
                UpdateCursor2P();
            }

            if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                Select2P();
            }
        }

        // 両方が2体ずつ選んだらSpaceで移動
        if (player1Finished && player2Finished)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                // 1Pの選択結果を保存
                CharacterSelectData.player1Selections =
                    new List<int>(player1Selections);

                // 2Pの選択結果を保存
                CharacterSelectData.player2Selections =
                    new List<int>(player2Selections);

                Debug.Log("1P選択：" + string.Join(",", player1Selections));
                Debug.Log("2P選択：" + string.Join(",", player2Selections));

                // 次のシーンへ移動
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }

    // 1Pカーソル移動
    void UpdateCursor1P()
    {
        cursor1P.position = redPoints[redIndex].position;
    }

    // 2Pカーソル移動
    void UpdateCursor2P()
    {
        cursor2P.position = bluePoints[blueIndex].position;
    }

    // 1P決定
    void Select1P()
    {
        if (player1Selections.Contains(redIndex))
        {
            return;
        }

        player1Selections.Add(redIndex);

        int markIndex = player1Selections.Count - 1;

        marks1P[markIndex].position =
            redPoints[redIndex].position + markOffset;

        marks1P[markIndex].gameObject.SetActive(true);

        if (player1Selections.Count >= 2)
        {
            player1Finished = true;
            cursor1P.gameObject.SetActive(false);
            Debug.Log("1P選択完了！");
        }
        else
        {
            MoveToNextRed();
        }
    }

    // 2P決定
    void Select2P()
    {
        if (player2Selections.Contains(blueIndex))
        {
            return;
        }

        player2Selections.Add(blueIndex);

        int markIndex = player2Selections.Count - 1;

        marks2P[markIndex].position =
            bluePoints[blueIndex].position + markOffset;

        marks2P[markIndex].gameObject.SetActive(true);

        if (player2Selections.Count >= 2)
        {
            player2Finished = true;
            cursor2P.gameObject.SetActive(false);
            Debug.Log("2P選択完了！");
        }
        else
        {
            MoveToNextBlue();
        }
    }

    // 1Pの次の未選択位置へ
    void MoveToNextRed()
    {
        for (int i = 0; i < 6; i++)
        {
            redIndex = (redIndex + 1) % 6;

            if (!player1Selections.Contains(redIndex))
            {
                UpdateCursor1P();
                return;
            }
        }
    }

    // 2Pの次の未選択位置へ
    void MoveToNextBlue()
    {
        for (int i = 0; i < 6; i++)
        {
            blueIndex = (blueIndex + 1) % 6;

            if (!player2Selections.Contains(blueIndex))
            {
                UpdateCursor2P();
                return;
            }
        }
    }
}
