namespace SecScrub.Core;

public static class ShannonEntropy
{
    /// <summary>
    /// Computes the Shannon entropy (in bits per character) of the given string.
    /// </summary>
    public static double Compute(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return 0.0;
        }

        Dictionary<char, int> frequencies = [];
        foreach (char c in value)
        {
            frequencies[c] = frequencies.GetValueOrDefault(c) + 1;
        }

        double entropy = 0.0;
        double length = value.Length;
        foreach (int count in frequencies.Values)
        {
            double probability = count / length;
            entropy -= probability * Math.Log2(probability);
        }

        return entropy;
    }
}
