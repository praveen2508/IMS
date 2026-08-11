namespace IMS.Common
{
    public static class CommonHelper
    {
        public static Guid GenerateId() => Guid.NewGuid();
        public static DateTime GenerateDateTime() => DateTime.UtcNow;
    }
}
