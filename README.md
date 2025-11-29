# unity-ios-declared-age-range

## Introduction
This project provides a third-party solution for Unity developers to access Apple's Declared Age Range API on iOS. As a Unity developer myself, I encountered the lack of official support or readily available third-party integrations for this API, which led me to implement this plugin.

While I'm not a professional iOS/Swift developer, I hope this implementation serves as a helpful resource for other Unity developers facing similar challenges. I acknowledge that there may be areas for improvement or potential bugs. Therefore, I warmly welcome any contributions, suggestions, or bug reports via Pull Requests or Issues. Your collaboration is greatly appreciated!

## Apple's Documents
[Design safe and age‑appropriate experiences for your apps and games](https://developer.apple.com/kids/#declared-age)

[Declared Age Range API](https://developer.apple.com/documentation/declaredagerange/)

[Next steps for apps distributed in Texas](https://developer.apple.com/news/?id=2ezb6jhj)

[Developer Forums](https://developer.apple.com/forums/tags/declared-age-range)

## ⚠️ Limitations
The Declared Age Range API is an actively updating feature, and there is a possibility that it may not function correctly until the Texas SB2420 law takes effect on January 1, 2026. Please refer to the [official Apple documentation]((https://developer.apple.com/documentation/declaredagerange/)) or [developer forums](https://developer.apple.com/forums/tags/declared-age-range) for related information.

## Prerequisites (Build and Test)
- XCode 26.2 beta or later
- iOS 26.2 beta or later

## Downloads
Plese Download the package from the
[GitHub releases page](https://github.com/orikwon-dev/unity-ios-declared-age-range/releases).

## Project Structure
```
## Project Structure

The plugin adheres to the standard Unity-iOS plugin structure, organized by responsibility:

Source/
├── Runtime/                         # Core Unity C# Scripts
│   ├── DeclaredAgeRangeHandler.cs   # Singleton API Handler & C# Callback Logic
│   └── DeclaredAgeRangeResponse.cs  # Data Model for JSON Deserialization
├── NativeBridge/                    # C# P/Invoke Bridge Layer
│   └── DeclaredAgeRangeBridge.cs    # C# extern methods definition
└── Plugins/
    └── iOS/                         # Native Implementation for iOS
        ├── DeclaredAge.swift        # Swift Logic (Apple DeclaredAgeRange API)
        └── DeclaredAgeBridge.mm     # Objective-C++ Bridge (Handles UnitySendMessage)
```

## Usage
The plugin exposes a single entry point through the safe Singleton pattern. The result from the native side is handled asynchronously via a C# callback (`Action<DeclaredAgeRangeResponse>`).

### Basic Example
```csharp
using UnityEngine;
using DeclaredAgeRange.Runtime;

public class AgeRangeCaller : MonoBehaviour
{
    // 1. Simply call RequestAgeRange on the Singleton instance.
    public void Test()
    {
        DeclaredAgeRangeHandler.Instance.RequestAgeRange(OnResponse);
    }

    // 2. The response is handled here with a strongly-typed object.
    private void OnResponse(DeclaredAgeRangeResponse response)
    {
        // DeclaredAgeRangeResponse includes status, lowerBound, upperBound, etc.
        Debug.Log(response.ToString()); 
    }
}
```

## Manual Xcode Setup (Crucial!)

Failure to complete the following steps will prevent the API from being called or cause issues with the response not returning.

### 1. Capability
You must enable the necessary capability within your Xcode project:

1.  Navigate to **Targets** > **Signing & Capabilities**.
2.  Click **`+ Capability`**.
3.  Select and add **`Declared Age Range`**.

> **Note:** This Capability must also be enabled in your App ID within the Apple Developer Portal for the entitlement to take effect.

### 2. Framework
You need to link the required system framework to your build:

1.  Navigate to **Targets** > **UnityFramework** (or your main target, depending on setup) > **Build Phases**.
2.  Expand **Link Binary With Libraries**.
3.  Click **`+`** and add **`DeclaredAgeRange.framework`**.

## License
See [LICENSE](LICENSE) file for details.