
using UnityEngine;
using TMPro;
using StarterAssets;

public class FinishLine : MonoBehaviour
{
    public GameObject winPanel;
    public TMP_Text messageText;

    private bool finished = false;

    private void Start()
    {
        winPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("Player"))
            return;

        if (StarManager.instance.starCount >= 5)
        {
            finished = true;
            winPanel.SetActive(true);

            // Stop player movement
            FirstPersonController controller =
                other.GetComponent<FirstPersonController>();

            if (controller == null)
                controller = other.GetComponentInParent<FirstPersonController>();

            if (controller != null)
                controller.enabled = false;

            messageText.text = "YOU WIN!\nAll 5 Stars Collected!";
        }
        else
        {
            int remaining = 5 - StarManager.instance.starCount;

            messageText.text =
                "Collect " + remaining + " more stars to finish!";
        }
    }
}
