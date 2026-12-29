using RougeLite.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows how the run ended and leads back to the hub.</summary>
public class RunResultScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private Button hubButton;
    [SerializeField] private GameObject starsRoot;
    [Tooltip("The bright stars, in the order in which they are earned.")]
    [SerializeField] private GameObject[] earnedStars;
    [SerializeField] private GameObject defeatCross;

    private void Start()
    {
        hubButton.onClick.AddListener(ReturnToHub);
        GamepadFocus.UseScreen(hubButton);

        if (!RunResultSession.HasResult)
        {
            Debug.LogError("RunResultScreen: There is no result to show. Returning to the hub.", this);
            ReturnToHub();
            return;
        }

        // The run is over: no fighting and no other windows until the hub is loaded.
        if (InputManager.Instance != null)
        {
            InputManager.Instance.EnableUIMap();
        }

        bool isWin = RunResultSession.ResultType == RunResultType.Win;
        AudioPlayer.Play(isWin ? Sound.Win : Sound.Lose);
        titleText.text = isWin ? "Victory" : "Defeat";
        summaryText.text = RunResultSession.Summary;
        starsRoot.SetActive(isWin);
        defeatCross.SetActive(!isWin);
        for (int i = 0; i < earnedStars.Length; i++)
        {
            earnedStars[i].SetActive(i < RunResultSession.Stars);
        }
    }

    private void ReturnToHub()
    {
        RunResultSession.Clear();
        HubReturn.Go();
    }
}
