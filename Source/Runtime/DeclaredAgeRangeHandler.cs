using System;
using UnityEngine;

namespace DeclaredAgeRange.Runtime
{
    /// <summary>
    /// A Unity component class for calling the Declared Age Range API and receiving responses.
    /// Written as a MonoBehaviour to handle asynchronous responses from Swift with UnitySendMessage.
    /// </summary>
    public class DeclaredAgeRangeHandler : MonoBehaviour
    {
        #region  Singleton
        private static DeclaredAgeRangeHandler _instance;
        private static readonly object _lock = new object();
        private static bool _appIsQuitting = false;

        public static DeclaredAgeRangeHandler Instance
        {
            get
            {
                if (_appIsQuitting)
                {
                    Debug.LogWarning("[Singleton] Instance 'DeclaredAgeRangeHandler' already destroyed on application quit. Won't create again - returning null.");
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindObjectOfType<DeclaredAgeRangeHandler>();

                        if (_instance == null)
                        {
                            var singletonObject = new GameObject();
                            _instance = singletonObject.AddComponent<DeclaredAgeRangeHandler>();
                            singletonObject.name = nameof(DeclaredAgeRangeHandler);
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
        
        private Action<DeclaredAgeRangeResponse> _onMessageReceived;
        
        /// <summary>
        /// Requests the user's age range, and the response is sent asynchronously.
        /// </summary>
        /// <param name="onReceive">Callback for when a response is received.</param>
        public void RequestAgeRange(Action<DeclaredAgeRangeResponse> onReceive)
        {
            _onMessageReceived = onReceive;
#if UNITY_IOS && !UNITY_EDITOR
            NativeBridge.DeclaredAgeRangeBridge.RequestAgeRange(nameof(DeclaredAgeRangeHandler), nameof(OnResponse));
#else
            _onMessageReceived?.Invoke(new DeclaredAgeRangeResponse());
#endif
        }
        
        /// <summary>
        /// A method called from Swift code with UnitySendMessage.
        /// </summary>
        /// <param name="jsonResponse">The value returned by customizing the Declared Age Range response with JSON.</param>
        public void OnResponse(string jsonResponse)
        {
            var response = JsonUtility.FromJson<DeclaredAgeRangeResponse>(jsonResponse);
            _onMessageReceived?.Invoke(response);
        }
    }
}

