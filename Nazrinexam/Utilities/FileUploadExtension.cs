namespace Nazrinexam.Utilities
{
    public static class FileUploadExtension
    {
        public static string SaveImage(this IFormFile formFile, IWebHostEnvironment env, string folder )
        {
            string path= Path.Combine( env.WebRootPath, folder );
            string fileName = formFile.FileName;
            string fullpath = Path.Combine(path, fileName);

            if (!Directory.Exists(path))
            { 
            Directory.CreateDirectory(path);
            }
            using (FileStream stream = new FileStream(fullpath, FileMode.Create))
            {
             formFile.CopyTo(stream);

            }
            return fullpath;
        }
    }
}
