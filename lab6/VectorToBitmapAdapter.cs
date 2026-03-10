namespace lab6
{
    public class VectorToBitmapAdapter : IImageAdapter
    {
        private VectorImage vectorImage;

        public VectorToBitmapAdapter(VectorImage vectorImage)
        {
            this.vectorImage = vectorImage;
        }

        public string Convert()
        {
            return vectorImage.GetVectorData() + " адаптовано до Bitmap";
        }
    }
}