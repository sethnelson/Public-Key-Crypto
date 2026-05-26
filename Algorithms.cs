using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography;

public static class Algorithms
{
    public static BigInteger FastModExponent(BigInteger b, BigInteger e, BigInteger n)
    {
        BigInteger product = 1;
        byte[] ebits = e.ToByteArray();
        for (int i = 0; i < ebits.Length; i++)
        {
            for (int j = 0; j < 8; j++) //loop on bits
            {
                if (((ebits[i] >> j) & 1) != 0) { product = product * b % n; } //update product if e-bit is set
                b = b * b % n;
            }
        }
        return product;
    }

    public static bool MRPrimeTest(BigInteger p, int k)
    {
        if (p < 2 || p == 2 || p % 2 == 0) return false;
        Random rng = new Random();
        BigInteger d = 0;
        BigInteger a = 0;
        int s = 0;
        BigInteger x = p - 1; //assigned temporarily here
        int i, j;

        // remove all powers of two
        while (x % 2 == 0)
        {
            x /= 2;
            s++;
        }

        // rearranged form of (p = 2^s * d + 1)
        d = (p - 1) / BigInteger.Pow(2, s);

        for (i = 0; i < k; i++)
        {
            //get some random 'a' between 1 and p-1
            a = NextBigInteger(rng, 1, p); //inclusive low range, exclusive high range
            x = FastModExponent(a, d, p);
            if ((x % p) == 1 || (x % p) == (p - 1))
            {
                continue;
            }
            else
            {
                for (j = 0; j < (s - 1); j++)
                {
                    x = FastModExponent(x, 2, p);
                    if (x % p == (p - 1)) break;
                }
                if (j == (s - 1)) return false; //Out of attempts. Do not pass go, do not collect $200
            }
        }
        return true;
    }

    /*
    * Extended Euclidean algorithm for calculating greatest common denominator and any remainder.
    */
    public static (BigInteger, BigInteger, BigInteger) ExtEuclidian(BigInteger a, BigInteger b)
    {
        var s = new List<BigInteger>();
        var t = new List<BigInteger>();
        BigInteger ta, tb, q, r, prev_r = 0;
        ta = a; //temp a
        tb = b; //temp b
        r = a % b; //remainder

        s.Add(1); s.Add(0);
        t.Add(0); t.Add(1);

        int i = 2;
        while (r != 0)
        {
            prev_r = r;
            q = ta / tb;
            ta = tb;
            tb = r;
            r = ta % tb;
            s.Add(s[i - 2] - (s[i - 1] * q));
            t.Add(t[i - 2] - (t[i - 1] * q));
            i++;
        }
        return (prev_r, s[i - 1], t[i - 1]);
    }

    /*
        * MakeLargeRandom returns a random number that is guaranteed as having:
        * 1. the bitlength specified
        * 2. the highest-order bit set
        * 3. the lowest-order bit set (number is odd)
    */
    public static BigInteger MakeLargeRandom(this RandomNumberGenerator rng, int bitlength)
    {
        byte[] BigNum = new byte[(bitlength + 7) / 8];
        rng.GetBytes(BigNum);
        byte highOrderBit = (byte)(1 << (bitlength - 1) % 8); // the bit belonging to highest-order byte
        byte highOrderMask = (bitlength % 8 == 0) ? (byte)0xFF : (byte)(0xFF >> (8 - (bitlength % 8))); // Mask off upper bits for speedup.
        BigNum[0] &= highOrderMask;
        while ((BigNum[0] & highOrderBit) == 0 //highest-order bit
              || (BigNum[BigNum.Length - 1] & 1) == 0) //lowest-order bit
        {
            rng.GetBytes(BigNum); //try again
            BigNum[0] &= highOrderMask; //mask off bits that are above range
        }
        var rv = new BigInteger(BigNum, isUnsigned: true, isBigEndian: true);
        return rv;
    }

    /*
     * MakeLargeSafePrime tests and rejects randomly generated numbers until it finds one that:
     * 1. passes the Miller-Rabin test
     * 2. (p - 1) / 2  also passes the Miller-Rabin test
    */
    public static BigInteger MakeLargeSafePrime(int bitlength)
    {
        var rng = RandomNumberGenerator.Create();
        BigInteger maybePrime;
        //generate smaller value, then test larger value
        do
        {
            maybePrime = MakeLargeRandom(rng, bitlength - 1);
            while (!MRPrimeTest(maybePrime, 2) || !MRPrimeTest((maybePrime * 2) + 1, 2)) // 94% odds both are prime
            {
                maybePrime = MakeLargeRandom(rng, bitlength - 1);
            }
        } while (!MRPrimeTest(maybePrime, 6) || !MRPrimeTest((maybePrime * 2) + 1, 6)); //now let's make sure it's 99.98% odds before accepting
        return (maybePrime * 2) + 1;
    }

    /*
     * A *bounded* BigInteger random number selector to produce 'a' for Diffie-Hellman.
     * Found here: https://stackoverflow.com/questions/17357760/how-can-i-generate-a-random-biginteger-within-a-certain-range
    */
    public static BigInteger NextBigInteger(this Random random,
    BigInteger minValue, BigInteger maxValue)
    {
        if (minValue > maxValue) throw new ArgumentException();
        if (minValue == maxValue) return minValue;
        BigInteger zeroBasedUpperBound = maxValue - 1 - minValue; // Inclusive
        Debug.Assert(zeroBasedUpperBound.Sign >= 0);
        byte[] bytes = zeroBasedUpperBound.ToByteArray();
        Debug.Assert(bytes.Length > 0);
        Debug.Assert((bytes[bytes.Length - 1] & 0b10000000) == 0);

        // Search for the most significant non-zero bit
        byte lastByteMask = 0b11111111;
        for (byte mask = 0b10000000; mask > 0; mask >>= 1, lastByteMask >>= 1)
        {
            if ((bytes[bytes.Length - 1] & mask) == mask) break; // We found it
        }

        while (true)
        {
            random.NextBytes(bytes);
            bytes[bytes.Length - 1] &= lastByteMask;
            var result = new BigInteger(bytes);
            Debug.Assert(result.Sign >= 0);
            if (result <= zeroBasedUpperBound) return result + minValue;
        }
    }
}