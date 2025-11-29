import UIKit
import DeclaredAgeRange
import Foundation
import PermissionKit

@_silgen_name("UnitySendMessage")
public func UnitySendMessage(_ objName: UnsafePointer<CChar>?, _ methodName: UnsafePointer<CChar>?, _ msg: UnsafePointer<CChar>?)

@objc public enum ResultState: Int{
    case ok
    case denied
    case notAvailable
    case networkError
    case unknown
}

@MainActor
@objc(DeclaredAgeRangeHandler)
public class DeclaredAgeRangeHandler : NSObject{
    
    @objc public func requestAgeRange(
        in viewController: UIViewController,
        receiverGameObject: String,  // Add argument for UnitySendMessage
        receiverMethod: String
    )
    {
        guard #available(iOS 26.2, *) else{
            _sendNotEligibleRespone(receiverGameObject: receiverGameObject,receiverMethod: receiverMethod)
            return;
        }
        
        Task {
            var isEligible: Bool = true;
            
            do{
                isEligible = try await AgeRangeService.shared.isEligibleForAgeFeatures
            }catch AgeRangeService.Error.notAvailable{
                isEligible = false
            }catch{
                isEligible = false;
                print("Unhandled error: \(error)")
            }
            
            guard isEligible else{
                _sendNotEligibleRespone(receiverGameObject: receiverGameObject, receiverMethod: receiverMethod)
                return;
            }
            
            // Let's define the values to be used in Unity.
            var ageRangeDeclaration: String = "none" // Age verification method information
            var lowerBound: Int = 0    // Minimum range of user's age range
            var upperBound: Int = 1000 // Maximum range of user's age range
            let resultState: ResultState
            
            if(isEligible){
                do{
                    let response = try await AgeRangeService.shared.requestAgeRange(ageGates: 18, in: viewController);
                    switch response{
                    case let.sharing(range):
                        resultState = .ok
                        lowerBound = range.lowerBound ?? 0
                        upperBound = range.upperBound ?? 1000
                        ageRangeDeclaration = range.ageRangeDeclaration.map{
                            String(describing: $0)
                        } ?? "none"
                    case .declinedSharing:
                        resultState = .denied
                    @unknown default:
                        resultState = .unknown
                    }
                }catch AgeRangeService.Error.invalidRequest {
                    resultState = .networkError
                    print("AgeRange Service NetworkError or Invalid Request")
                } catch AgeRangeService.Error.notAvailable {
                    resultState = .notAvailable
                    print("AgeRange Service Not Available")
                } catch {
                    resultState = .unknown
                    print("Unhandled error: \(error)")
                }
            }
            else{
                lowerBound = 18
                upperBound = 1000
                ageRangeDeclaration = "selfDeclared"
                resultState = .ok
            }
            

            _sendResponseToUnity(receiverGameObject:receiverGameObject,
                                 receiverMethod:receiverMethod,
                                 result: resultState,
                                 lowerBound: lowerBound,
                                 upperBound: upperBound,
                                 ageRangeDeclaration: ageRangeDeclaration,
                                 isEligible: isEligible)
        }
    }
    
    private func _sendNotEligibleRespone(receiverGameObject: String,  // Add argument for UnitySendMessage
                                         receiverMethod: String,){
        _sendResponseToUnity(
            receiverGameObject: receiverGameObject,
            receiverMethod: receiverMethod,
            result: .ok,
            lowerBound: 18,
            upperBound: 1000,
            ageRangeDeclaration: "selfDeclared",
            isEligible: false)
    }
    
    private func _sendResponseToUnity(receiverGameObject: String,  // Add argument for UnitySendMessage
                                      receiverMethod: String,
                                      result: ResultState,
                                      lowerBound: Int,
                                      upperBound: Int,
                                      ageRangeDeclaration: String,
                                      isEligible: Bool){
        
        let response =  DeclaredAgeRangeResponse(status: result.rawValue,
                                       lowerBound: lowerBound,
                                       upperBound: upperBound,
                                       ageRangeDeclaration: ageRangeDeclaration,
                                       isEligibleForAgeFeatures: isEligible)
        
        let resultJsonString = response.toJsonString();
        UnitySendMessage(
            (receiverGameObject as NSString).utf8String,
            (receiverMethod as NSString).utf8String,
            (resultJsonString as NSString).utf8String
        )
    }
}
