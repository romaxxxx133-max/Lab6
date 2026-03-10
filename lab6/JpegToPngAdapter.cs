namespace lab6
{
    public class JpegToPngAdapter : IImageAdapter
    {
        private JpegImage jpegImage;

        public JpegToPngAdapter(JpegImage jpegImage)
        {
            this.jpegImage = jpegImage;
        }

        public string Convert()
        {
            return jpegImage.GetJpegData() + " адаптовано до PNG";
        }
    }
}