var solution = new Solution();

Console.WriteLine(solution.NumPlaylists(3, 2, 1)); // Example: Should output 2 for A B A, B A B
Console.WriteLine(solution.NumPlaylists(2, 2, 0)); // Example: Should output 2 for A B, B A
Console.WriteLine(solution.NumPlaylists(3, 2, 0)); // Example: Should output 6

public class Solution
{
    private const long MOD = 1000000007;

    public int NumPlaylists(int N, int M, int B)
    {
        // dp[i,j] = number of playlists of length i using j distinct songs
        long[,] dp = new long[N + 1, M + 1];

        // Base case: playlist of length 0 with 0 songs is valid (empty playlist)
        dp[0, 0] = 1;

        // Fill DP table
        for (int i = 1; i <= N; i++)
        {
            for (int j = 0; j <= Math.Min(i, M); j++)
            {
                // Option 1: Add a new song (not used before)
                // Choose from (M - (j-1)) remaining songs
                if (j > 0)
                {
                    dp[i, j] = (dp[i, j] + dp[i - 1, j - 1] * (M - (j - 1)) % MOD) % MOD;
                }

                // Option 2: Reuse a song from the j songs already used
                // Ensure it wasn't used in the last B positions
                if (j > 0 && i > B)
                {
                    dp[i, j] = (dp[i, j] + dp[i - 1, j] * (long)Math.Max(j - B, 0) % MOD) % MOD;
                }
            }
        }

        return (int)dp[N, M];
    }
}