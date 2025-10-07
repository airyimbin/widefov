using UnityEngine;
using UnityEngine.UI;

public class ToggleImageOnKeyPress : MonoBehaviour
{
    public Image targetImage;
    public Sprite newSprite;
    public KeyCode triggerKey = KeyCode.F;

    public Sprite originalSprite;
    private bool isShowingNewSprite = false;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(triggerKey))
        {
            if (targetImage == null) return;

            if (isShowingNewSprite)
            {
                // Switch back to the original
                targetImage.sprite = originalSprite;
            }
            else
            {
                // Switch to the new sprite
                targetImage.sprite = newSprite;
            }

            isShowingNewSprite = !isShowingNewSprite;
        }
    }
}