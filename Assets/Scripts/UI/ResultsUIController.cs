
using UnityEngine;
using TMPro;

public class ResultsUIController : MonoBehaviour
{
    [Header("Result Texts")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text winnerNamesText;
    [SerializeField] private TMP_Text endReasonText;

    [Header("Scene Manager")]
    [SerializeField] private ResultsSceneManager sceneManager;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;

    private void Start()
    {
        DisplayResult();
    }

    private void DisplayResult()
    {
        if (GameResultData.WinnerNames == null ||
            GameResultData.WinnerNames.Count == 0)
        {
            resultTitleText.text = "Se termino la partida";

            winnerNamesText.text =
                "No hay información del resultado.";

            endReasonText.text = "";

            return;
        }

        if (GameResultData.IsDraw)
        {
            resultTitleText.text = "¡La partida resulto en un empate!";

            winnerNamesText.text =
                "Jugadores empatados:\n" +
                string.Join(
                    "\n",
                    GameResultData.WinnerNames
                );
        }
        else
        {
            resultTitleText.text = "Y el ganador de la partida es: ";

            winnerNamesText.text =
                "Ganador:\n" +
                GameResultData.WinnerNames[0];
        }

        endReasonText.text =
            GameResultData.EndReason;
    }

    public void OnNewMatchButtonClicked()
    {
        sceneManager.RequestNewMatch();
    }

    public void OnMainMenuButtonClicked()
    {
        sceneManager.ReturnToMainMenu();
    }

    public void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
