using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AudioSystem.Data
{

    public class AudioSfxData : AudioDataBase
    {
        public float spatialBlend = 1.0f;
        private void OnEnable()
        {
            isLoop = false;
        }
    }
}