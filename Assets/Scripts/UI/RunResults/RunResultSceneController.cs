using UnityEngine;
using RougeLite.Run;

public class RunResultSceneController : MonoBehaviour
{
    [SerializeField] private EndGameResultUI resultUI;
    [SerializeField] private bool logRunResultSummary = false;

    private void Start()
    {
        GamePause.Clear();
        if (logRunResultSummary)
        {
            Debug.Log($"RunResultSceneController: Start with HasResult={RunResultSession.HasResult}, ResultType={RunResultSession.ResultType}, Stars={RunResultSession.Stars}.");
        }

        if (!RunResultSession.HasResult)
        {
            Debug.LogError("RunResultSceneController: No run result session was available. Returning to hub.", this);
            ReturnToHub();
            return;
        }

        if (resultUI == null)
        {
            resultUI = GetComponentInChildren<EndGameResultUI>(true);
        }

        if (resultUI == null)
        {
            Debug.LogError("RunResultSceneController: EndGameResultUI reference is missing. Returning to hub.", this);
            ReturnToHub();
            return;
        }

        bool showNextButton = RunResultSession.ResultType == RunResultType.Win;
        if (!resultUI.TryShow(RunResultSession.ResultType, RunResultSession.Stars, showNextButton, showCloseButton: false, RunResultSession.Summary))
        {
            Debug.LogError("RunResultSceneController: EndGameResultUI failed to show the result. Returning to hub.", this);
            ReturnToHub();
        }
    }

    public void ReturnToHub()
    {
        RunResultSession.Clear();
        HubReturn.Go();
    }
}
