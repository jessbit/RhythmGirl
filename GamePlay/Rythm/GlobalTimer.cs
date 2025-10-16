using System;
using UnityEngine;

public class GlobalTimer : MonoSingleton<GlobalTimer>
{
        public static bool start;
        public static float startTime;
        public static float curTime;
        public static float curFixedTime;
        public static float dspTime;
        protected static float pauseTime;
        protected static float pauseFixedTime;
        private void Update()
        {
                if (!start)
                {
                        return;
                }
                else
                {
                        curTime += Time.deltaTime;
                }
        }

        private void FixedUpdate()
        {
                if (!start)
                {
                        pauseFixedTime += Time.fixedDeltaTime;
                }
                else curFixedTime += Time.fixedDeltaTime;
        }

        public static float GetTime()
        {
                return (float)AudioSettings.dspTime - dspTime;
        }
        public static float GetGameTime()
        {
                return Time.time-startTime;
        }
        public static float GetFixedTime()
        {
                return curFixedTime-startTime;
        }

        public static void StartTimer()
        {
                start = true;
                startTime = Time.time;
                dspTime = GetNowTimer();
        }
        public static void PauseTimer()
        {
                start = false;
                pauseTime = Time.time;
        }
        public static void ResumeTimer()
        {
                start = true;
                pauseTime = Time.time - pauseTime;
                startTime += pauseTime;
                pauseTime = 0;
        }

        public static void ResetTimer()
        {
                start = false;
                startTime = 0;
                dspTime = 0;
                curFixedTime = 0;
                curTime = 0;
        }
        public static float GetNowTimer()
        {
                return (float)AudioSettings.dspTime;
        }
}