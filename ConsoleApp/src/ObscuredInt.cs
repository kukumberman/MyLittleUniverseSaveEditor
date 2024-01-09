namespace CodeStage.AntiCheat.ObscuredTypes
{
    public sealed class ObscuredInt
    {
        public int currentCryptoKey;
        public int hiddenValue;
        public int fakeValue;
        public bool fakeValueActive;
        public bool inited;

        public int GetInt()
        {
            return currentCryptoKey ^ hiddenValue;
        }

        public void SetInt(int amount)
        {
            hiddenValue = currentCryptoKey ^ amount;
        }
    }
}
