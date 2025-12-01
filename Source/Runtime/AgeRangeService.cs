using System;
using UnityEngine;

namespace DeclaredAgeRange.Runtime
{
    /// <summary>
    /// A Unity component class for calling the Declared Age Range API and receiving responses.
    /// Written as a MonoBehaviour to handle asynchronous responses from Swift with UnitySendMessage.
    /// </summary>
    public class AgeRangeService : MonoBehaviour
    {
        #region  Singleton
        private static AgeRangeService _instance;
        private static readonly object _lock = new object();
        private static bool _appIsQuitting = false;

        public static AgeRangeService Instance
        {
            get
            {
                if (_appIsQuitting)
                {
                    Debug.LogWarning("[Singleton] Instance 'AgeRangeService' already destroyed on application quit. Won't create again - returning null.");
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindObjectOfType<AgeRangeService>();

                        if (_instance == null)
                        {
                            var singletonObject = new GameObject();
                            _instance = singletonObject.AddComponent<AgeRangeService>();
                            singletonObject.name = nameof(AgeRangeService);
                            DontDestroyOnLoad(singletonObject);
                        }
                    }
                    return _instance;
                }
            }
        }

        private void OnApplicationQuit()
        {
            _appIsQuitting = true;
        }
        #endregion
        
        private Action<AgeRangeResponse> _onResponse;
        
        /// <summary>
        /// Requests the user's age range, and the response is sent asynchronously.
        /// https://developer.apple.com/documentation/declaredagerange/agerangeservice/requestagerange(agegates:_:_:in:)-2go8c
        /// </summary>
        /// <param name="onReceive">Callback for when a response is received.</param>
        /// <param name="ageThreshold_0">The primary minimum age requirement for your app.</param>
        /// <param name="ageThreshold_1">An optional second age threshold for additional content tiers.</param>
        /// <param name="ageThreshold_2">An optional third age threshold for further content differentiation.</param>
        public void RequestAgeRange(Action<AgeRangeResponse> onReceive, int ageThreshold_0, int ageThreshold_1 = 0, int ageThreshold_2 = 0)
        {
            _onResponse = onReceive;
#if UNITY_IOS && !UNITY_EDITOR
            NativeBridge.DeclaredAgeRangeBridge.RequestAgeRange(
                nameof(AgeRangeService), 
                nameof(OnResponse),
                new []{ageThreshold_0, ageThreshold_1, ageThreshold_2});
#else
            _onResponse?.Invoke(new AgeRangeResponse());
#endif
        }
        
        /// <summary>
        /// A method called from Swift code with UnitySendMessage.
        /// </summary>
        /// <param name="jsonResponse">The value returned by customizing the Declared Age Range response with JSON.</param>
        public void OnResponse(string jsonResponse)
        {
            var response = JsonUtility.FromJson<AgeRangeResponse>(jsonResponse);
            _onResponse?.Invoke(response);
        }
    }
}

