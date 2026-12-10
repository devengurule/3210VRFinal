using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/RegisterReached")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "RegisterReached", message: "customer at register", category: "Events", id: "516f0de49061d9cea8d1ac7811b064c9")]
public sealed partial class RegisterReached : EventChannel { }

