using UnityEngine;

public class atkctrlbox1P_kama : MonoBehaviour
{
    public GameObject atkbox1P_kama;
    public GameObject getattackbox_Normal;
    public GameObject getattackbox_Strong;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        atkbox1P_kama = GameObject.Find("kamakiri - 1P");
        getattackbox_Normal = GameObject.Find("attack_box_1P_kamakiri");
        getattackbox_Strong = GameObject.Find("strongattack_box_1P_kama");
    }

    // Update is called once per frame
    void Update()
    {


        if (atkbox1P_kama.GetComponent<Player1PController_kamakiri>().strong == true)
        {
            getattackbox_Normal.SetActive(false);
            getattackbox_Strong.SetActive(true);
        }
        else if (atkbox1P_kama.GetComponent<Player1PController_kamakiri>().strong == false)
        {
            getattackbox_Normal.SetActive(true);
            getattackbox_Strong.SetActive(false);
        }


    }
}
