using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameMenu : MonoBehaviour
{

    public string sceneName = "01_Pantelleria";

    public GameObject uIGameStart;
    public GameObject player;

    public Sprite buttonNormal;
    public Sprite buttonLit;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayAgain() {
        // Debug.Log("PlayAgain() called");
        SceneManager.LoadScene(sceneName);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Additive);

        player.SetActive(false);   //  TODO: next time setup in Start() of main script
        uIGameStart.SetActive(true);
    }

    public void HighlightButton(GameObject button)   //  TODO: less redundancy, use less triggers in editor, not in dealer gameobject but extra script for pages?
    {
        // change image file of button
        button.GetComponent<Image>().sprite = buttonLit;
    }

    public void UnhighlightButton(GameObject button)
    {
        // change image file of button
        button.GetComponent<Image>().sprite = buttonNormal;
    }
}
