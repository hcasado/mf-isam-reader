using System.Text;

namespace LegacyIsam.Core.Text;

/// <summary>CP850 encoding for COBOL DISPLAY fields (verified: 0xA2 = ó).</summary>
public static class LegacyTextEncoding
{
    private static readonly object Gate = new();
    private static Encoding? _encoding;

    public static Encoding Get(int codePage = 850)
    {
        if (_encoding != null && _encoding.CodePage == codePage)
        {
            return _encoding;
        }

        lock (Gate)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _encoding = Encoding.GetEncoding(codePage);
            return _encoding;
        }
    }
}