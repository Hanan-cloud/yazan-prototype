using System.Threading.Tasks;
using Flock;
using Flock.Exceptions;
using Flock.Models;
using UnityEngine;

public class FlockFirstCall : MonoBehaviour
{
    private async void Start()
    {
        try
        {
            // A saved sign-in is restored as the SDK starts: wait for it, then sign in only when nobody is signed in.
            while (FlockClient.IsRestoringSession)
                await Task.Yield();
            if (!FlockClient.Instance.IsAuthenticated)
                await SignInWithThisDeviceAsync();

            GameSchema game = await FlockClient.Instance.Game.GetGameAsync();
            Debug.Log($"Signed in as {FlockClient.Instance.CurrentPlayerId}, playing {game.Name}");
        }
        catch (FlockException failed)
        {
            Debug.LogError(failed.Message);   // What is wrong, then a Fix: line.
        }
    }

    // A device logs in once registered; the first launch on a device registers it.
    private static async Task SignInWithThisDeviceAsync()
    {
        // With no id, both calls use the device id the SDK keeps for this install.
        try
        {
            await FlockClient.Instance.Authentication.LoginWithDeviceAsync();
        }
        catch (FlockException notRegistered) when (notRegistered.ErrorCode == FlockErrorCode.PlayerInvalidLoginCredentials)
        {
            // Registering creates the player and signs them in: no login follows.
            await FlockClient.Instance.Authentication.RegisterWithDeviceAsync();
        }
    }
}