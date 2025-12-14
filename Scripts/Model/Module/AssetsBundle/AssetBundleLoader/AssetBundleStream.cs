using System;
using System.IO;
using UnityEngine;

public class AssetBundleStream : FileStream
{
    private static readonly byte[] MaskTable = new byte[]
        {
            8, 74, 29, 100, 117, 103, 18, 42, 66, 36, 113, 26, 117, 15, 87, 107,
            82, 106, 13, 112, 95, 23, 11, 67, 13, 18, 114, 44, 82, 85, 75, 71,
            10, 24, 75, 46, 88, 10, 72, 49, 58, 6, 62, 104, 30, 113, 52, 117,
            32, 41, 96, 9, 49, 128, 7, 55, 116, 53, 100, 6, 28, 75, 122, 62,
            13, 13, 41, 97, 100, 77, 44, 106, 6, 32, 74, 45, 113, 83, 122, 108,
            69, 10, 60, 4, 16, 53, 123, 21, 57, 81, 9, 59, 124, 63, 14, 101,
            43, 23, 58, 100, 29, 67, 118, 93, 109, 123, 124, 5, 99, 101, 17, 36,
            88, 88, 63, 39, 65, 18, 118, 4, 72, 57, 71, 69, 61, 50, 75, 7
        };
    private static readonly int MaskCount = MaskTable.Length;

    public override bool CanRead => true;
    public override bool CanSeek => true;

    public AssetBundleStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool useAsync) : base(path, mode, access, share, bufferSize, useAsync)
    {
    }

    public AssetBundleStream(string path, FileMode mode) : base(path, mode)
    {
    }

    public override int Read(byte[] array, int offset, int count)
    {
        Debug.LogError($"array.length:{array.Length}  {offset}  {count} {Length} {Position}");
        var index = base.Read(array, offset, count);
        //int maskCount = Math.Min(array.Length, MaskCount);
        //for (int i = 0; i < maskCount; i++)
        //{
        //    array[i] ^= MaskTable[i];
        //}
        return index;
    }

    public override void Write(byte[] array, int offset, int count)
    {
        //int maskCount = Math.Min(array.Length, MaskCount);
        //for (int i = 0; i < maskCount; i++)
        //{
        //    array[i] ^= MaskTable[i];
        //}
        base.Write(array, offset, count);
    }
}
