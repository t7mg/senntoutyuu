using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class TapOrHoldExample : MonoBehaviour
{
    [SerializeField] private InputAction _inputAction;

    // PlayerControllerへの参照
    private PlayerController playerController;
    private Player2PController player2PController;
    private Player1PController_hati player1PController_hati;
    private Player2PController_hati player2PController_hati;
    private Player1PController_kuwagata player1PController_kuwa;
    private Player2PController_kuwagata player2PController_kuwa;

    // PlayerThrow_1P、2Pへの参照
    private PlayerThrow_1P playerThrow;
    private PlayerThrow_2P playerThrow_2P;

    // クモ操作用への参照
    private Player1PController_kumo spiderController;
    private Player2PController_kumo spiderController_2P;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        player2PController = GetComponent<Player2PController>();
        player1PController_hati = GetComponent<Player1PController_hati>();
        player2PController_hati = GetComponent<Player2PController_hati>();
        player1PController_kuwa = GetComponent<Player1PController_kuwagata>();
        player2PController_kuwa = GetComponent<Player2PController_kuwagata>();
        playerThrow = GetComponent<PlayerThrow_1P>();
        playerThrow_2P = GetComponent<PlayerThrow_2P>();

        spiderController = GetComponent<Player1PController_kumo>();
        spiderController_2P = GetComponent<Player2PController_kumo>();
    }

    private void OnEnable()
    {
        _inputAction.performed += OnPerformed;
        _inputAction.Enable();
    }

    private void OnDisable()
    {
        _inputAction.Disable();
        _inputAction.performed -= OnPerformed;
    }

    private void OnPerformed(InputAction.CallbackContext ctx)
    {
        // 既存のPlayerControllerの処理
        if (playerController != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    playerController.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    //if (playerThrow != null)
                    //{
                    //    playerThrow.OnThrowInputHeld();
                    //}
                    break;
            }
        }
        if (player2PController != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    player2PController.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    //if (playerThrow != null)
                    //{
                    //    playerThrow.OnThrowInputHeld();
                    //}
                    break;
            }
        }
        if (player1PController_hati != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    player1PController_hati.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    //if (playerThrow != null)
                    //{
                    //    playerThrow.OnThrowInputHeld();
                    //}
                    break;
            }
        }
        if (player2PController_hati != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    player2PController_hati.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    //if (playerThrow != null)
                    //{
                    //    playerThrow.OnThrowInputHeld();
                    //}
                    break;
            }
        }
        if (player1PController_kuwa != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    player1PController_kuwa.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    if (playerThrow != null)
                    {
                        playerThrow.OnThrowInputHeld();
                    }
                    break;
            }
        }
        if (player2PController_kuwa != null)
        {
            switch (ctx.interaction)
            {
                case TapInteraction:
                    Debug.Log("短押しされたよ！");

                    player2PController_kuwa.OnAttackInputPressed();
                    break;

                case HoldInteraction:
                    Debug.Log("長押しされたよ！");

                    if (playerThrow_2P != null)
                    {
                        playerThrow_2P.OnThrowInputHeld();
                    }
                    break;
            }
        }

        // クモ操作用の処理
        if (spiderController != null)
        {
            switch (ctx.interaction)
            {
                case HoldInteraction:
                    Debug.Log("クモの強攻撃");
                    spiderController.OnWebAttackInputHeld();
                    break;
            }
        }
        // クモ操作用の処理
        if (spiderController_2P != null)
        {
            switch (ctx.interaction)
            {
                case HoldInteraction:
                    Debug.Log("クモの強攻撃");
                    spiderController_2P.OnWebAttackInputHeld();
                    break;
            }
        }
    }

}
