using System.Runtime.InteropServices;

namespace DeclaredAgeRange.NativeBridge
{
    public static class DeclaredAgeRangeBridge
    {
#if UNITY_IOS
        [DllImport("__Internal")]
        private static extern void _RequestAgeRange(string receiverGameObject, 
                                                    string receiverMethod, 
                                                    int ageThreshold_0,
                                                    int ageThreshold_1,
                                                    int ageThreshold_2);
#endif

        public static void RequestAgeRange(string receiverGameObject, string receiverMethod, int[] ageGates)
        {
#if UNITY_IOS && !UNITY_EDITOR
            _RequestAgeRange(receiverGameObject, receiverMethod, ageGates[0], ageGates[1], ageGates[2]);
#endif
        }
    }
}
