using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System.IO;      // For file IO
using System;        // For DateTime

public class RandomImageTransition : MonoBehaviour
{
    private static readonly string[] dogs = {
        "dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",
"dogs/3994",
"dogs/3284",
"dogs/2403",
"dogs/1491",
"dogs/4045",
"dogs/7265",
"dogs/3994",
"dogs/10512",
"dogs/6556",
"dogs/4388",
"dogs/3854",
"dogs/10188",
"dogs/4427",
"dogs/2834",
"dogs/4696",


    };

    private static readonly string[] cats = {
        "cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",
"cats/5836",
"cats/1545",
"cats/11726",
"cats/2939",
"cats/3008",
"cats/10475",
"cats/12361",
"cats/634",
"cats/12320",
"cats/11940",
"cats/7421",
"cats/12442",
"cats/4651",
"cats/6054",
"cats/2621",

    };


    [Header("Grid Setup")]
    [Tooltip("Assign all 150 Image components here (18x12).")]
    [SerializeField] private List<Image> gridImages;

    [Header("Initial Sprites")]
    [Tooltip("init")]
    [SerializeField] private List<Sprite> initialSprites;

    [Header("Possible Sprites")]
    [Tooltip("Duration of the crossfade in seconds.")]
    [SerializeField] private List<Sprite> possibleSprites;

    [Header("Transition Settings")]
    [Tooltip("Duration of the crossfade in seconds.")]
    [SerializeField] private float transitionDuration = 30f;

    [Header("Key for Change Detected")]
    [Tooltip("KeyCode")]
    [SerializeField] private KeyCode detectKey =  KeyCode.A;

    [Header("Key for Start Transition")]
    [Tooltip("KeyCode")]
    [SerializeField] private KeyCode startKey = KeyCode.G;

    [Header("Key for Reset Images")]
    [Tooltip("KeyCode")]
    [SerializeField] private KeyCode resetKey = KeyCode.H;

    [Header("Key for Correct Position Mentioned")]
    [Tooltip("KeyCode")]
    [SerializeField] private KeyCode correctKey = KeyCode.Alpha1;

    [Header("Key for Incorrect Position Mentioned")]
    [Tooltip("KeyCode")]
    [SerializeField] private KeyCode incorrectKey = KeyCode.Alpha2;

    // Log file location
    private string logFilePath;

    // Keep references to any overlay images so we can remove them on reset
    private List<Image> activeOverlays = new List<Image>();

    private void Awake()
    {
        //Debug.Log("awake");
        //initialSprites = dogs
        //    .Select(Resources.Load<Sprite>)
        //    .Where(s => s != null)
        //    .ToList();
        //possibleSprites = cats
        //    .Select(Resources.Load<Sprite>)
        //    .Where(s => s != null)
        //    .ToList();
        // Build the path for TransitionsLog.txt in the Assets folder
        logFilePath = Path.Combine(Application.dataPath, "TransitionsLog.txt");
        Debug.Log(logFilePath);
        LogToFile("========1======================================================================");
    }

    private void Start()
    {
        // Basic checks
        if (gridImages.Count == 0)
        {
            Debug.LogError("No images assigned to 'gridImages'.");
            return;
        }
        if (initialSprites.Count != 150)
        {
            Debug.LogError("Not 150 sprites in initialSprites.");
            return;
        }
        if (initialSprites.Count != gridImages.Count)
        {
            Debug.LogError("The number of 'initialSprites' must match 'gridImages'.");
            return;
        }

        // Initialize each grid cell with its original sprite
        for (int i = 0; i < gridImages.Count; i++)
        {
            gridImages[i].sprite = initialSprites[i];
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(startKey))
        {
            TriggerRandomTransitions();
        }

        if (Input.GetKeyDown(resetKey))
        {
            ResetAllSprites();
        }
        if (Input.GetKeyDown(correctKey))
        {
            CorrectPosition();
        }
        if (Input.GetKeyDown(incorrectKey))
        {
            IncorrectPosition();
        }

    }

    public void DetermineQuadrant(string input)
    {
        try
        {

            string position = ExtractPosition(input);

            // Parse the position string
            string[] parts = position.Split(',');
            if (parts.Length != 2)
            {
                Debug.LogError("Position must be in format 'row,col'");
                return;
            }

            if (!int.TryParse(parts[0], out int row) || !int.TryParse(parts[1], out int col))
            {
                Debug.LogError("Row and column must be integers");
                return;
            }
            row--;
            col--;
            // Check if position is within valid range (0-10 for rows, 0-15 for columns)
            if (row < 0 || row > 10 || col < 0 || col > 15)
            {
                Debug.LogError("Position out of grid boundaries (11 rows x 16 columns)");
                return;
            }
            
            // Determine quadrant
            // Rows 0-4 are top half, 5-10 are bottom half
            // Columns 0-7 are left half, 8-15 are right half
            string quadrant;
            if (row <= 4 && col <= 7)
            {
                quadrant = "Top Left"; // Quadrant 1
            }
            else if (row <= 4 && col >= 8)
            {
                quadrant = "Top Right"; // Quadrant 2
            }
            else if (row >= 5 && col <= 7)
            {
                quadrant = "Bottom Left"; // Quadrant 3
            }
            else // row >= 5 && col >= 8
            {
                quadrant = "Bottom Right"; // Quadrant 4
            }

            // Output the result to the Unity console
            LogToFile($"Position {position} is in quadrant {quadrant}");

            // You could also return the quadrant if needed
            // return quadrant;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error determining quadrant: {e.Message}");
        }
    }
    private string ExtractPosition(string input)
    {
        // Use regex to extract the row,col pattern
        Match match = Regex.Match(input, @"(\d+,\d+)");

        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        // If no pattern match, return the original string
        // (the rest of the code will handle validation)
        return input;
    }


    private void TriggerRandomTransitions()
    {
        if (gridImages.Count < 5 || possibleSprites.Count == 0)
        {
            Debug.LogWarning("Not enough images or possible sprites to transition.");
            return;
        }
        LogToFile($"-----------------------------------------------------------------");
        // Choose 5 random images
        var randomImages = gridImages
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(1)
            .ToList();
        string[] rowcol = new string[0];
        // Log which images are about to transition
        foreach (var img in randomImages)
        {
            int index = gridImages.IndexOf(img);
            string filename = gridImages.IndexOf(img).ToString();
            rowcol = img.ToString().Split(",");
            //int col = (index / 11)+1;    
            //int row = (index % 11)+1;
            LogToFile($"Transition START at [Row {rowcol[0]}, Col {rowcol[1]}] ::: {img.ToString()}");
            DetermineQuadrant(img.ToString());
        }

        // Start each transition
        foreach (var img in randomImages)
        {
            int index = gridImages.IndexOf(img);
            var newSprite = possibleSprites[index];
            // 1) Random delay 6-10 seconds
            float randomDelay = UnityEngine.Random.Range(6f, 10f);
            LogToFile($"Sprite: {newSprite}");

            StartCoroutine(TransitionImage(img, newSprite, transitionDuration, randomDelay, rowcol[0], rowcol[1]));
        }
    }

    /// <summary>
    /// Resets the entire grid to original sprites,
    /// stopping all coroutines and destroying any overlays.
    /// </summary>
    /// 
    int count = 1;
    private void ResetAllSprites()
    {
        StopAllCoroutines();

        // Destroy leftover overlays
        foreach (var overlay in activeOverlays)
        {
            if (overlay != null) Destroy(overlay.gameObject);
        }
        activeOverlays.Clear();

        // Restore original sprites
        for (int i = 0; i < gridImages.Count; i++)
        {
            gridImages[i].sprite = initialSprites[i];
            // Ensure alpha is fully opaque
            var c = gridImages[i].color;
            c.a = 1f;
            gridImages[i].color = c;
        }

        Debug.Log($"All sprites reset to original, and all transition overlays removed. {count}");
        count++;
    }

    /// <summary>
    /// Coroutine that:
    /// 1) Waits a random delay (6-10s).
    ///    - If J is pressed => "Too early"
    /// 2) Crossfades for transitionDuration.
    ///    - If J is pressed => log partial time
    /// 3) If crossfade finishes => wait for J => "Too late"
    /// </summary>
    private IEnumerator TransitionImage(Image targetImage, Sprite newSprite, float duration, float randomDelay, string row, string col)
    {
        //int index = gridImages.IndexOf(targetImage);
        //int row = index / 18;
        //int col = index % 18;

        
        float delayElapsed = 0f;
        while (delayElapsed < randomDelay)
        {
            if (Input.GetKeyDown(detectKey))
            {
                // J pressed BEFORE crossfade => "Too early"
                LogToFile($"Too early at [Row {row}, Col {col}] (before transition)");
                yield break; // Stop entirely, no crossfade
            }
            delayElapsed += Time.deltaTime;
            yield return null;
        }

        // 2) Start crossfade
        Sprite oldSprite = targetImage.sprite;
        Color oldColor = targetImage.color;

        // Create overlay
        Image overlayImage = Instantiate(targetImage, targetImage.transform.parent);
        overlayImage.sprite = newSprite;
        activeOverlays.Add(overlayImage);

        // Overlay starts transparent
        Color overlayColor = overlayImage.color;
        overlayColor.a = 0f;
        overlayImage.color = overlayColor;

        float elapsed = 0f;
        bool forciblyStoppedDuringCrossfade = false;
        while (elapsed < duration)
        {
            if (Input.GetKeyDown(detectKey))
            {
                // Pressed J during the crossfade => log partial time
                LogToFile($"Stopped after {elapsed:F2}s at [Row {row}, Col {col}] (partial transition)");
                forciblyStoppedDuringCrossfade = true;
                break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Crossfade
            overlayColor.a = t;
            overlayImage.color = overlayColor;

            Color tempOldColor = oldColor;
            tempOldColor.a = 1f - t;
            targetImage.color = tempOldColor;

            yield return null;
        }

        if (forciblyStoppedDuringCrossfade)
        {
            // We do NOT destroy the overlay => partial crossfade remains
            // The coroutine ends here
            yield break;
        }

        // Crossfade finished naturally
        // Set final sprite fully
        targetImage.sprite = newSprite;
        targetImage.color = oldColor; // alpha = 1
        Destroy(overlayImage.gameObject);
        activeOverlays.Remove(overlayImage);

        // 3) After finishing, wait until J is pressed => "Too late"
        while (true)
        {
            if (Input.GetKeyDown(detectKey))
            {
                // Pressed J after the transition => "Too late"
                LogToFile($"Too late {elapsed:F2}s at [Row {row}, Col {col}] (transition already complete)");
                break;
            }
            yield return null;
        }
    }
    private void CorrectPosition()
    {
        LogToFile($"Correct Position Mentioned");
    }

    private void IncorrectPosition()
    {
        LogToFile($"Incorrect Position Mentioned");
    }
    /// <summary>
    /// Helper to append a line to the log file with the current date/time.
    /// </summary>
    /// 
    private void LogToFile(string message)
    {
        string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string logLine = $"{timeStamp} - {message}\n";

        try
        {
            File.AppendAllText(logFilePath, logLine);
            Debug.Log(logLine);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to write to log file: {e.Message}");
        }
    }
}
