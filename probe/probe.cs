using System.Runtime.InteropServices;
using System.Security.Cryptography;
Console.WriteLine($"OS: {RuntimeInformation.OSDescription} | .NET {Environment.Version}");
Console.WriteLine($"MLDsa.IsSupported={MLDsa.IsSupported} Shake256.IsSupported={Shake256.IsSupported}");
try
{
    using var key = MLDsa.GenerateKey(MLDsaAlgorithm.MLDsa65);
    var data = new byte[64];
    var sig = key.SignData(data);
    using var pub = MLDsa.ImportMLDsaPublicKey(MLDsaAlgorithm.MLDsa65, key.ExportMLDsaPublicKey());
    Console.WriteLine($"ML-DSA-65 sign+verify: {pub.VerifyData(data, sig)} (signature {sig.Length} B)");
}
catch (Exception e) { Console.WriteLine($"ML-DSA-65: {e.GetType().Name}: {e.Message}"); }
