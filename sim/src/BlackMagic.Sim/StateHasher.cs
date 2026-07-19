using System.Security.Cryptography;

namespace BlackMagic.Sim;

/// <summary>
/// Hashes the full sim state via the stable serialization in
/// <see cref="Simulation.WriteState"/>. SHA-256 over a byte-identical stream:
/// if two machines disagree on a single bit of state, the hashes diverge.
/// </summary>
public static class StateHasher
{
    public static byte[] Snapshot(Simulation sim)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            sim.WriteState(writer);
        }
        return stream.ToArray();
    }

    public static string HashHex(Simulation sim)
    {
        var hash = SHA256.HashData(Snapshot(sim));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
