
public class Solution
{
    private const long MOD = 1_000_000_007;

    public int CountGoodNumbers(long n)
    {
        long evenPositions = (n + 1) / 2;
        long oddPositions = n / 2;

        long evenCount = Power(5, evenPositions);
        long oddCount = Power(4, oddPositions);

        return (int)((evenCount * oddCount) % MOD);
    }

    private long Power(long number, long exponent)
    {
        long result = 1;

        while (exponent > 0)
        {
            if (exponent % 2 == 1)
            {
                result = (result * number) % MOD;
            }

            number = (number * number) % MOD;

            exponent /= 2;
        }

        return result;
    }
}
