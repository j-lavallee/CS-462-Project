using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerLoadNextScene : MonoBehaviour
{
    [SerializeField] private string nextScene;
    [SerializeField] TransitionScene transitionScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            transitionScene.LoadScene(nextScene);
        }
    }
}
