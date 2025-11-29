using System.Runtime.InteropServices;

namespace DeclaredAgeRange.NativeBridge
{
    public static class DeclaredAgeRangeBridge
    {
#if UNITY_IOS
        [DllImport("__Internal")]
        private static extern void _RequestAgeRange(string receiverGameObject, string receiverMethod);
#endif

        public static void RequestAgeRange(string receiverGameObject, string receiverMethod)
        {
#if UNITY_IOS && !UNITY_EDITOR
            _RequestAgeRange(receiverGameObject, receiverMethod);
#endif
        }
    }
}
