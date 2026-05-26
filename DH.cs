/*
* This program worked in concert with an instructor-provided server to complete the DH key exchange.
*/

using System.Numerics;
using System.Security.Cryptography;
using System.Text;

public class DH
{
    static public void GenerateKeys()
    {
        var largePrime = Algorithms.MakeLargeSafePrime(1024);
        Console.WriteLine($"prime modulus: {largePrime}");

        var a = Algorithms.NextBigInteger(new Random(), 1, largePrime - 1);
        Console.WriteLine($"private key:   {a}");

        var pubKey = Algorithms.FastModExponent(5, a, largePrime); // g^a (mod p)
        Console.WriteLine($"public key:    {pubKey}\nEnter Bob's Key: ");

        var input = Console.ReadLine() ?? string.Empty; //receive Bob's key from console
        var B = BigInteger.Parse(input);

        var gab = Algorithms.FastModExponent(B, a, largePrime); // B^a (mod p)
        Console.WriteLine($"g^ab:          {gab}");

        byte[] bytes = new byte[gab.GetByteCount()];
        gab.TryWriteBytes(bytes, out _, isUnsigned: true, isBigEndian: true);

        Console.Write($"symmetric key: ");
        var hash = SHA256.HashData(bytes);
        for (int i = 0; i < 16; i++)
        {
            Console.Write($"{Convert.ToString(hash[i], 16).PadLeft(2, '0')}"); //print symmetric key as hex
        }
    }

    static public void Decipher()
    {
        var AES = Aes.Create();
        string key = "<hardcode symmetric key here>";
        string cbcIV = "<hardcode cbc initialization vector>";
        AES.Key = Convert.FromHexString(key);
        AES.Mode = CipherMode.CBC;
        AES.IV = Convert.FromHexString(cbcIV);

        string ciphertext = "<hardcode the ciphertext here>";
        byte[] cipherBytes = Convert.FromHexString(ciphertext);
        byte[] plaintext = AES.DecryptCbc(cipherBytes, AES.IV, PaddingMode.PKCS7);
        Console.WriteLine(Encoding.UTF8.GetString(plaintext));
    }
}

