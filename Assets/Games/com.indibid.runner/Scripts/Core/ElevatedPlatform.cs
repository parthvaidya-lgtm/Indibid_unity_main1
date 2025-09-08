using Dreamteck.Forever;
using UnityEngine;
using static com.indibid.runner.Types;

namespace com.indibid.runner.Core
{

    public class ElevatedPlatform : SegmentObjectSettings
    {
        [SerializeField] float m_PlatformHeight = 3.2f;
        [SerializeField] float m_RampLength = 10;

        [SerializeField] bool m_HasRamp = true;

        public float PlatformHeight { get => m_PlatformHeight; set => m_PlatformHeight = value; }
        public float RampLength { get => m_RampLength; set => m_RampLength = value; }
        public bool HasRamp { get => m_HasRamp; set => m_HasRamp = value; }
    }
}
