using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Random = UnityEngine.Random;

public class BatteryPanel : MonoBehaviour
{
    [SerializeField] private List<GameObject> sockets;
    private Dictionary<GameObject, IXRSelectInteractable> socketsAndBatteries = new Dictionary<GameObject, IXRSelectInteractable>();
    [SerializeField] private int batteriesIn;
    [SerializeField] private AudioSource audioSource;

    public static event Action NoCharge;
    public static event Action Charged;

    private void OnEnable()
    {
        audioSource = GetComponent<AudioSource>();
        LowerFencePart.UseBattery += SpendBattery;
    }

    private void OnDisable()
    {
        LowerFencePart.UseBattery -= SpendBattery;
    }

    private void SpendBattery()
    {
        GameObject chosen = sockets[Random.Range(0, sockets.Count - 1)];
        GameObject battery = socketsAndBatteries[chosen].transform.gameObject;

        XRSocketInteractor socket = chosen.GetComponent<XRSocketInteractor>();
        socket.interactionManager.SelectExit(socket, socketsAndBatteries[chosen]);

        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.electricExplosion));

        Destroy(battery);
    }

    public void SocketSelect(GameObject socketOwner)
    {
        XRSocketInteractor socket = socketOwner.GetComponent<XRSocketInteractor>();

        IXRSelectInteractable interactable = socket.GetOldestInteractableSelected();

        if (interactable.transform.gameObject.name.Contains("Battery"))
        {
            sockets.Add(socketOwner);
            socketsAndBatteries.Add(socketOwner, interactable);
            batteriesIn++;

            if (batteriesIn > 0) Charged?.Invoke();
        }
        else
        {
            socket.interactionManager.SelectExit(socket, interactable);
        }
    }

    public void SocketExit(GameObject socketOwner)
    {
        if (sockets.Contains(socketOwner))
        {
            sockets.Remove(socketOwner);
            socketsAndBatteries.Remove(socketOwner);
            batteriesIn--;

            if (batteriesIn <= 0) NoCharge?.Invoke();
        }
    }
}
