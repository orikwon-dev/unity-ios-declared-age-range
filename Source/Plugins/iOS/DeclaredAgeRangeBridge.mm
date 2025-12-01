#import <Foundation/Foundation.h>
#import "UnityFramework/UnityFramework-Swift.h"
#import "UnityFramework/UnityFramework.h" // UnitySendMessage

extern "C" {
    void _RequestAgeRange(const char* receiverGameObject, 
                          const char* receiverMethod, 
                          int ageThreshold_0,
                          int ageThreshold_1,
                          int ageThreshold_2)
    {
        NSString *gameObjectName = [NSString stringWithUTF8String:receiverGameObject];
        NSString *methodName = [NSString stringWithUTF8String:receiverMethod];
        
        DeclaredAgeRangeHandler *handler = [[DeclaredAgeRangeHandler alloc] init];
        UIViewController *unityVC = UnityGetGLViewController();

 
        [handler requestAgeRangeIn:unityVC receiverGameObject:gameObjectName receiverMethod:methodName threshold1:ageThreshold_0 threshold2:ageThreshold_1 threshold3:ageThreshold_2];
    }
}
