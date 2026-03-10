namespace lab6
{
    public class PngToVectorAdapter : IImageAdapter
    {
        private PngImage pngImage;

        public PngToVectorAdapter(PngImage pngImage)
        {
            this.pngImage = pngImage;
        }

        public string Convert()
        {
            return pngImage.GetPngData() + " адаптовано до Vector";
        }
    }
}