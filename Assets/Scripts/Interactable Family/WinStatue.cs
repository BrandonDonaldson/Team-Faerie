using UnityEngine;

public class WinStatue : Interactable
{
    [SerializeField] SceneMana SceneManagement;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnStartUp();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void ReturnResult(MenuState category, int action)
    {
        base.ReturnResult(category, action);
        if (category == MenuState.Action && action == 3)
        {
            SceneManagement.LoadSceneByName("WinMenu");
        }
    }
}
