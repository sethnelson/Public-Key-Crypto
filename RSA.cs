using System.Numerics;
using System.Text;

public class MyRSA
{
    public static (BigInteger d, BigInteger n) GenerateVals(int bitlength, int e)
    {
        BigInteger p, q, n, phi, d, s, t, gcd;
        do
        {
            p = Algorithms.MakeLargeSafePrime(bitlength);
            q = Algorithms.MakeLargeSafePrime(bitlength);
            n = p * q;
            phi = (p - 1) * (q - 1);
            (gcd, s, t) = Algorithms.ExtEuclidian(e, phi);
        } while (gcd != 1); //safeguard in case p and q are coprime
        d = Algorithms.FastModExponent(s + phi, 1, phi); //ensures d is a positive value
        Console.WriteLine($"p: {p}\nq: {q}\nn: {n}\nphi: {phi}\nd: {d}");
        return (d, n);
    }

    public static BigInteger Encrypt(string message, BigInteger e, BigInteger n)
    {
        byte[] messageBytes = Encoding.ASCII.GetBytes(message);
        var m = new BigInteger(messageBytes, isUnsigned: true, isBigEndian: true);
        return Algorithms.FastModExponent(m, e, n);
    }

    public static string Decrypt(BigInteger c, BigInteger d, BigInteger n)
    {
        byte[] b = Algorithms.FastModExponent(c, d, n).ToByteArray();
        BigInteger m = new BigInteger(b, isUnsigned: true, isBigEndian: true);
        byte[] messageBytes = m.ToByteArray();
        return Encoding.ASCII.GetString(messageBytes);
    }
}