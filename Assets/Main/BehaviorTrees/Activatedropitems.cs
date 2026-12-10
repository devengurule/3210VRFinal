using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/Activatedropitems")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "Activatedropitems", message: "Drop Items", category: "Events", id: "6f473462abfa627f5fa8d66ea8db9b6c")]
public sealed partial class Activatedropitems : EventChannel { }

