using System;
using UnityEngine;

namespace SDG.Unturned
{
    [AddComponentMenu("Unturned Scripts/Mythical Effect Controller")]
    public class MythicalEffectController : MonoBehaviour
    {
        [NonSerialized]
        public GameObject systemPrefab;

        [NonSerialized]
        public Transform systemTransform;
    }
}
