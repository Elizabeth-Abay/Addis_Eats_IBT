namespace AddisEats.Service;

public static class FileErrorCodes
{
	public const string EmptyFile = "FILE_EMPTY";
	public const string FileTooLarge = "FILE_TOO_LARGE";
	public const string DisallowedExtension = "FILE_DISALLOWED_EXTENSION";
	public const string InvalidContentType = "FILE_INVALID_CONTENT_TYPE";
	public const string InvalidSignature = "FILE_INVALID_SIGNATURE";
	public const string NotFound = "FILE_NOT_FOUND";
}

public sealed record FileValidationResult(bool IsValid, string? ErrorCode = null, string? ErrorMessage = null)
{
	public static FileValidationResult Success() => new(true);
	public static FileValidationResult Fail(string code, string message) => new(false, code, message);
}

public static class FileUploadValidator
{
	// Allowed signatures (magic bytes) mapped by extension
	private static readonly Dictionary<string, (string[] ContentTypes, byte[][] Signatures)> AllowedRules =
		new(StringComparer.OrdinalIgnoreCase)
		{
			[".jpg"] = (
				new[] { "image/jpeg" },
				new[] { new byte[] { 0xFF, 0xD8, 0xFF } }
			),
			[".jpeg"] = (
				new[] { "image/jpeg" },
				new[] { new byte[] { 0xFF, 0xD8, 0xFF } }
			),
			[".png"] = (
				new[] { "image/png" },
				new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } }
			),
			[".webp"] = (
				new[] { "image/webp" },
				new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } } // "RIFF" (bytes 8..11 are "WEBP")
			),
			[".pdf"] = (
				new[] { "application/pdf" },
				new[] { new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D } } // "%PDF-"
			)
		};

	public static async Task<FileValidationResult> ValidateAsync(
		IFormFile? file,
		Stream readableStream,
		long maxBytes,
		IReadOnlySet<string> allowedExtensions,
		CancellationToken ct = default)
	{
		// 1. Presence & empty check
		if (file is null || file.Length == 0)
			return FileValidationResult.Fail(FileErrorCodes.EmptyFile, "Uploaded file is empty.");

		// 2. Size check
		if (file.Length > maxBytes)
			return FileValidationResult.Fail(
				FileErrorCodes.FileTooLarge,
				$"File exceeds the maximum allowed size of {maxBytes / (1024 * 1024)} MB.");

		// 3. Extension check
		var ext = Path.GetExtension(file.FileName);
		if (string.IsNullOrWhiteSpace(ext) ||
			!allowedExtensions.Contains(ext) ||
			!AllowedRules.TryGetValue(ext, out var rule))
		{
			return FileValidationResult.Fail(
				FileErrorCodes.DisallowedExtension,
				$"File extension '{ext}' is not permitted.");
		}

		// 4. Content-Type header check
		if (!rule.ContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
		{
			return FileValidationResult.Fail(
				FileErrorCodes.InvalidContentType,
				$"Content type '{file.ContentType}' does not match extension '{ext}'.");
		}

		// 5. Magic-byte signature check + stream rewind
		var maxHeaderLength = rule.Signatures.Max(s => s.Length);
		var headerBuffer = new byte[Math.Max(maxHeaderLength, 12)];

		readableStream.Position = 0;
		var bytesRead = await readableStream.ReadAsync(headerBuffer.AsMemory(0, headerBuffer.Length), ct);

		// Always rewind the stream after inspecting bytes
		readableStream.Position = 0;

		bool signatureMatches = rule.Signatures.Any(sig =>
			bytesRead >= sig.Length &&
			headerBuffer.AsSpan(0, sig.Length).SequenceEqual(sig));

		// Extra check for WebP ("RIFF....WEBP")
		if (signatureMatches && ext.Equals(".webp", StringComparison.OrdinalIgnoreCase))
		{
			signatureMatches = bytesRead >= 12 &&
							   headerBuffer[8] == (byte)'W' &&
							   headerBuffer[9] == (byte)'E' &&
							   headerBuffer[10] == (byte)'B' &&
							   headerBuffer[11] == (byte)'P';
		}

		if (!signatureMatches)
		{
			return FileValidationResult.Fail(
				FileErrorCodes.InvalidSignature,
				"File content signature does not match the declared file type.");
		}

		return FileValidationResult.Success();
	}
}