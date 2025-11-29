import Foundation

struct DeclaredAgeRangeResponse: Codable {
    let status: Int
    let lowerBound: Int
    let upperBound: Int
    let ageRangeDeclaration: String
    let isEligibleForAgeFeatures: Bool
    
    func toJsonString() -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .prettyPrinted
        
        do {
            let data = try encoder.encode(self)
            if let jsonString = String(data: data, encoding: .utf8) {
                return jsonString
            }
        } catch {
            print("Error encoding DeclaredAgeResult to JSON: \(error)")
        }
        return "{}"
    }
}
