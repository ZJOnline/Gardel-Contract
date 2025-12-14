namespace GPCommon
{
    public class StampGenerator
    {

        private byte _index;
        private readonly byte _max;

        public StampGenerator(byte max = byte.MaxValue)
        {
            _index = byte.MinValue;
            _max = max;
        }

        public byte GetStamp()
        {
            if (_index >= _max)
            {
                _index = byte.MinValue;
                return _index;
            }

            return ++_index;
        }
    }
}
