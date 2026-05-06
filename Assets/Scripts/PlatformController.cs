using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public GameObject currentPanel;
    /*public GameObject currentPanelButtons;*/
    public GameObject nextPlatform;
    public GameObject currentLocationTitle;
    public GameObject nextLocationTitle;
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            audioSource.Play();
            Debug.Log("Player entered zone");

            currentPanel.SetActive(true);
            currentLocationTitle.SetActive(false);
            /*currentPanelButtons.SetActive(true);*/
            if(nextPlatform != null)
            {
                nextPlatform.SetActive(true);
                nextLocationTitle.SetActive(true);

            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left zone");
            currentPanel.SetActive(false);
            /*currentPanelButtons.SetActive(false);*/
        }
    }
}
