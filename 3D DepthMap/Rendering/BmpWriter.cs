using System;
using System.IO;
using System.Text;

public static class BmpWriter
{
    // «аписывает RGB-буфер в BMP (24-бит, bottom-up)
    public static void Write(string path, byte[] rgbPixels, int width, int height)
    {
        int rowStride = ((width * 3 + 3) / 4) * 4; // выравнивание строки до 4 байт
        int pixelDataSize = rowStride * height;
        int fileSize = 14 + 40 + pixelDataSize;

        using var fs = File.Create(path);
        using var bw = new BinaryWriter(fs);

        // BITMAPFILEHEADER (14 байт)
        bw.Write((byte)'B'); bw.Write((byte)'M');
        bw.Write(fileSize);
        bw.Write((short)0); bw.Write((short)0);
        bw.Write(14 + 40); // offset до пикселей

        // BITMAPINFOHEADER (40 байт)
        bw.Write(40);              // размер заголовка
        bw.Write(width);
        bw.Write(height);          // положительный = bottom-up
        bw.Write((short)1);        // planes
        bw.Write((short)24);       // bits per pixel
        bw.Write(0);               // compression (BI_RGB)
        bw.Write(pixelDataSize);
        bw.Write(2835);            // X pixels per meter (~72 DPI)
        bw.Write(2835);            // Y pixels per meter
        bw.Write(0);               // colors used
        bw.Write(0);               // important colors

        // ѕиксели: BMP хранит BGR и строки снизу вверх
        byte[] padding = new byte[rowStride - width * 3];
        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                int src = (y * width + x) * 3;
                bw.Write(rgbPixels[src + 2]); // B
                bw.Write(rgbPixels[src + 1]); // G
                bw.Write(rgbPixels[src]);     // R
            }
            if (padding.Length > 0) bw.Write(padding);
        }
    }
}