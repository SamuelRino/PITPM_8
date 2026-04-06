namespace ClassLib
{
    public static class Operations
    {
        public static int ToPower3(int a)
        {
            if (a > 1290) throw new ArgumentException("Куб данного числа не помещается в типе int");
            return a * a * a;
        }
    }
}
