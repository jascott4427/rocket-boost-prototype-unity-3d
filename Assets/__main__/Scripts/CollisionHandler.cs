using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float loadLevelDelay = 2f;

    [SerializeField] AudioClip deathAudio;
    [SerializeField] AudioClip successAudio;

    [SerializeField] ParticleSystem deathParticles;
    [SerializeField] ParticleSystem successParticles;

    AudioSource audioSource;
    SphereCollider sphereCollider;

    bool isControllable = true;

    private void Start() 
    {
        audioSource = GetComponent<AudioSource>();
        sphereCollider = GetComponent<SphereCollider>();
    }

    private void Update() 
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys() 
    {  
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        } 
        else if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ReloadLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            sphereCollider.enabled = !GetComponent<Collider>().enabled;
        }
    }

    private void OnCollisionEnter(Collision other) 
    {
        if (!isControllable) {return;}

        switch (other.gameObject.tag) 
        {
            case "Friendly":
                Debug.Log("Friendly object hit");
                break;
            case "Fuel":
                Debug.Log("Fuel hit");
                break;
            case "Finish":
                StartSuccessSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    void ReloadLevel() 
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        EnableMovement();
        SceneManager.LoadScene(currentScene);
    }

    void LoadNextLevel() 
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings) {
            nextScene = 0;
        }
        EnableMovement();
        SceneManager.LoadScene(nextScene);
    }

    void StartCrashSequence() 
    {
        Debug.Log("Unidentified object hit");
        StartSequenceFromMethod("ReloadLevel", deathAudio, deathParticles);
    }

    void StartSuccessSequence() 
    {
        Debug.Log("Finish line reached");
        StartSequenceFromMethod("LoadNextLevel", successAudio, successParticles);
    }

    void StartSequenceFromMethod(string method, AudioClip audioClip, ParticleSystem particles) 
    {
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        DisableMovement();
        particles.Play();
        Invoke(method, loadLevelDelay);
    }

    void EnableMovement() 
    {
        GetComponent<Movement>().enabled = true;
        isControllable = true;
    }
    void DisableMovement() 
    {
        GetComponent<Movement>().enabled = false;
        isControllable = false;
    }
}
