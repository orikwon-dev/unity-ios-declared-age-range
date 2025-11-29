namespace DeclaredAgeRange.Runtime
{
    /// <summary>
    /// How the user's age information is defined.
    /// Written with reference to Apple's official documentation.
    /// </summary>
    public enum AgeRangeDeclaration
    {
        none = 0, // A placeholder for invalid responses, as this value does not exist in the actual API documentation.
        selfDeclared,
        paymentChecked,
        governmentIDChecked,
        checkedByOtherMethod,
        guardianDeclared,
        guardianPaymentChecked,
        guardianGovernmentIDChecked,
        guardianCheckedByOtherMethod
    }
    
    /// <summary>
    /// An enum that categorizes the API's responses.
    /// This was added for convenience and can be modified as needed (Swift code must also be modified).
    /// </summary>
    public enum ResultState
    {
        ok = 0,
        denied,
        notAvailable,
        networkError,
        unknown
    }

    /// <summary>
    /// A class for deserializing the JSON that wraps the response of requestAgeRange(native).
    /// This structure was created for convenience and can be modified as needed (Swift code must also be modified).
    /// </summary>
    [System.Serializable]
    public class DeclaredAgeRangeResponse
    {
        public int status;
        public int lowerBound;
        public int upperBound;
        public string ageRangeDeclaration;
        public bool isEligibleForAgeFeatures;

        public override string ToString()
        {
            var sb = new System.Text.StringBuilder("[DeclaredAgeRangeResponse]");
            sb.AppendLine($"status: {status}");
            sb.AppendLine($"lowerBound: {lowerBound}");
            sb.AppendLine($"upperBound: {upperBound}");
            sb.AppendLine($"ageRangeDeclaration: {ageRangeDeclaration}");
            sb.AppendLine($"isEligibleForAgeFeatures: {isEligibleForAgeFeatures}");
            return sb.ToString();
        }
    }
}
