using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DealerController : MonoBehaviour
{
    // dialog box
    // public GameObject player;

    public GameObject UIDialog;
    public float dialogDistance = 2.0f;
    public bool showShop = false;

    public Animator animator;

    public Sprite buttonNormal;
    public Sprite buttonLit;

    // public GameObject buttonShotgun;   //  TODO: How to access child GameObjects?
    // public GameObject buttonRPG;

    public GameObject text1;
    public GameObject text2;
    public GameObject cost1;
    public GameObject cost2;

    public GameObject player;


    // Start is called before the first frame update
    void Start()
    {
        animator = UIDialog.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // get Player current position
        // GameObject player = GameObject.Find("PlayerAlex");

        if ((player.transform.position - transform.position).magnitude < dialogDistance)
        {
            // UIDialog.SetActive(true);
            // play animation UIDialogFadeIn
            // animator.SetBool("DialogFadeIn", true);
            ActivateDialog(player);
            
        }
        else
        {
            // animator.SetBool("DialogFadeIn", false);
            // UIDialog.SetActive(false);
            DeactivateDialog();
        }
    }

    void ActivateDialog(GameObject player)
    {
        // get wealth from Player in script
        PlayerController playerController = player.GetComponent<PlayerController>();
        int wealth = playerController.wealth;

        if (wealth >= 3)
        {
            showShop = true;  // TODO: SwitchPage function

            if (showShop == true)
            {
                // Activate GameObject child "Page2" of UIDialog
                // UIDialog.transform.GetChild(0).gameObject.SetActive(false);

                // Q: How to get child GameObject by name?
                // A: https://discussions.unity.com/t/how-to-find-a-child-gameobject-by-name/31255/2

                GameObject page1 = transform.Find("UIDialog/Mask/Page1").gameObject;
                GameObject page2 = transform.Find("UIDialog/Mask/Page2").gameObject;

                page1.SetActive(false);
                page2.SetActive(true);
            }
        }

        // UIDialog.SetActive(true);
        // play animation UIDialogFadeIn
        animator.SetBool("DialogFadeIn", true);
    }

    void DeactivateDialog()
    {
        // UIDialog.SetActive(false);
        animator.SetBool("DialogFadeIn", false);
    }

    public void HighlightButton(GameObject button)   //  TODO: less redundancy, use less triggers in editor, not in dealer gameobject but extra script for pages?
    {
        // change image file of button
        button.GetComponent<Image>().sprite = buttonLit;

        if (button.name == "Button1")
        {
            // Hide Text2 GameObjects
            text2.SetActive(false);
            cost2.SetActive(false);

            // Display Text1 GameObjects
            text1.SetActive(true);
            cost1.SetActive(true);
        }
        else if (button.name == "Button2")
        {
            // Hide Text1 GameObjects
            text1.SetActive(false);
            cost1.SetActive(false);
        
            // Display Text2 GameObjects
            text2.SetActive(true);
            cost2.SetActive(true);
        }
    }

    public void UnhighlightButton(GameObject button)
    {
        // change image file of button
        button.GetComponent<Image>().sprite = buttonNormal;
        // Hide Text1 GameObjects
        text1.SetActive(false);
        cost1.SetActive(false);
        // Hide Text2 GameObjects
        text2.SetActive(false);
        cost2.SetActive(false);
    }
}
