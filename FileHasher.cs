using System.IO.Hashing;
using System.Security.Cryptography;

namespace Hashtag
{
	internal sealed record HashResult(string Sha256, string Sha1, string Md5, string Crc32);

	internal static class FileHasher
	{
		public static HashResult Compute(string path, CancellationToken cancellation)
		{
			using var sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
			using var sha1 = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
			using var md5 = IncrementalHash.CreateHash(HashAlgorithmName.MD5);
			var crc32 = new Crc32();
			byte[] buffer = new byte[1024 * 1024];

			using FileStream stream = File.OpenRead(path);
			int bytesRead;
			while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
			{
				cancellation.ThrowIfCancellationRequested();
				Parallel.Invoke(
					() => sha256.AppendData(buffer, 0, bytesRead),
					() => sha1.AppendData(buffer, 0, bytesRead),
					() => md5.AppendData(buffer, 0, bytesRead),
					() => crc32.Append(buffer.AsSpan(0, bytesRead)));
			}

			return new HashResult(
				Convert.ToHexString(sha256.GetHashAndReset()),
				Convert.ToHexString(sha1.GetHashAndReset()),
				Convert.ToHexString(md5.GetHashAndReset()),
				crc32.GetCurrentHashAsUInt32().ToString("X8"));
		}
	}
}
