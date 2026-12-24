#nullable enable

#if UFEEL_TESTS
using Godot;

namespace UFeel.Tests
{
    /// <summary>Writes the pictures of the other suites. A face is remembered only from pictures that change.</summary>
    internal static class Fixtures
    {
        public static void WriteAFaceUnderAChangingLight()
        {
            using Image face = Image.LoadFromFile("res://face.jpg");
            for (int step = 0; step < 7; step++)
            {
                using Image picture = (Image)face.Duplicate();
                for (int y = 0; y < picture.GetHeight(); y++)
                {
                    for (int x = 0; x < picture.GetWidth(); x++)
                    {
                        Color pixel = picture.GetPixel(x, y);
                        float light = step / 255f;
                        picture.SetPixel(x, y, new Color(pixel.R + light, pixel.G + light, pixel.B + light));
                    }
                }

                Check.Equal(Error.Ok, picture.SavePng($"res://face_{step:D3}.png"));
            }
        }
    }
}
#endif
