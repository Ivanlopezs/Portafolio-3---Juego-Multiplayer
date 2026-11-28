using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PhotonView))]
public class ResultsSceneManager : MonoBehaviourPunCallbacks
{
    [Header("References")]
    [SerializeField] private ResultsUIController resultsUI;

    private PhotonView resultsView;
    private HashSet<int> readyPlayers = new HashSet<int>();

    private bool localPlayerReady;
    private bool rematchStarted;
    private bool leavingRoom;

    private void Awake()
    {
        resultsView = GetComponent<PhotonView>();
    }

    public void RequestNewMatch()
    {
        if (rematchStarted || localPlayerReady)
            return;

        if (GameSettings.SelectedMode == GameMode.Local ||
            !PhotonNetwork.InRoom)
        {
            GameResultData.Clear();
            SceneManager.LoadScene("MainGame");
            return;
        }

        localPlayerReady = true;

        if (resultsUI != null)
            resultsUI.SetStatus("Esperando a los demás jugadores...");

        resultsView.RPC(
            nameof(RegisterRematchReady),
            RpcTarget.MasterClient,
            PhotonNetwork.LocalPlayer.ActorNumber
        );
    }

    [PunRPC]
    private void RegisterRematchReady(
        int actorNumber,
        PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient || rematchStarted)
            return;

        if (info.Sender == null ||
            info.Sender.ActorNumber != actorNumber)
        {
            return;
        }

        readyPlayers.Add(actorNumber);

        int totalPlayers = PhotonNetwork.PlayerList.Length;

        if (resultsUI != null)
        {
            resultsUI.SetStatus(
                "Jugadores listos: " +
                readyPlayers.Count + " / " + totalPlayers
            );
        }

        CheckAllPlayersReady();
    }

    private void CheckAllPlayersReady()
    {
        if (!PhotonNetwork.IsMasterClient || rematchStarted)
            return;

        int totalPlayers = PhotonNetwork.PlayerList.Length;

        if (readyPlayers.Count < totalPlayers)
            return;

        rematchStarted = true;

        PhotonNetwork.RemoveRPCs(PhotonNetwork.LocalPlayer);

        GameResultData.Clear();

        if (resultsUI != null)
            resultsUI.SetStatus("¡Iniciando nueva partida!");

        PhotonNetwork.LoadLevel("MainGame");
    }

    public void ReturnToMainMenu()
    {
        if (leavingRoom)
            return;

        if (GameSettings.SelectedMode == GameMode.Local ||
            !PhotonNetwork.InRoom)
        {
            GameResultData.Clear();
            SceneManager.LoadScene("MainMenu");
            return;
        }

        leavingRoom = true;

        if (resultsUI != null)
            resultsUI.SetStatus("Saliendo de la sala...");

        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        if (!leavingRoom)
            return;

        GameResultData.Clear();
        SceneManager.LoadScene("MainMenu");
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (!PhotonNetwork.IsMasterClient || rematchStarted)
            return;

        readyPlayers.Remove(otherPlayer.ActorNumber);

        CheckAllPlayersReady();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        readyPlayers.Clear();
        localPlayerReady = false;
        rematchStarted = false;

        if (resultsUI != null)
        {
            resultsUI.SetStatus(
                "El anfitrión cambió. Confirmen nuevamente para continuar."
            );
        }
    }
}