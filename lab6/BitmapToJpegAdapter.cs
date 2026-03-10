namespace lab6
{
    public class BitmapToJpegAdapter : IImageAdapter
    {
        private BitmapImage bitmapImage;

        public BitmapToJpegAdapter(BitmapImage bitmapImage)
        {
            this.bitmapImage = bitmapImage;
        }

        public string Convert()
        {
            return bitmapImage.GetBitmapData() + " адаптовано до JPEG";
        }
    }
}