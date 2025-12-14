using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GPCommon
{
    [Serializable]
    public class BundlePatch
    {
        public string Version;
        public List<BundleFileItem> Items = new List<BundleFileItem>();
    }

    [Serializable]
    public class BundleFileItem
    {
        public string FileName;
        public string Hash;
        public long SizeInByte;
        public bool IsBundle;
        public long SizeDeltaInByte;
        public string Info;
    }

    public class BundleFileItemComparer : EqualityComparer<BundleFileItem>
    {
        public override bool Equals(BundleFileItem x, BundleFileItem y)
        {
            return x.Hash == y.Hash;
        }

        public override int GetHashCode(BundleFileItem obj)
        {
            return obj.Hash.GetHashCode();
        }
    }
}