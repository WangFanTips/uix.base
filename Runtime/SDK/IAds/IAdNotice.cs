namespace GameFramework.SDK
{
    public interface IAdNotice
    {
        void OnAdPlayComplete(int count);
        void OnAdError(string err);
    }
}
