using System;
namespace USR.Mobile.Utils
{
    public class FileUtils
    {
        public static bool WriteFeatureToFile(byte[] bfile, string filePath, string fileName)
        {
            BufferedStream bos = null;
            FileStream fos = null;
            bool save = false;
            try
            {
                Directory.CreateDirectory(filePath);
                string fullFilePath = Path.Combine(filePath, fileName);
                if (File.Exists(fullFilePath))
                    File.Delete(fullFilePath);
                fos = new FileStream(fullFilePath, FileMode.CreateNew);
                bos = new BufferedStream(fos);
                bos.Write(bfile, 0, bfile.Length);
                save = true;
            }
            catch (IOException e)
            {
                Console.WriteLine(e.StackTrace);
            }
            finally
            {
                if (bos != null)
                {
                    bos.Close();
                }
                if (fos != null)
                {
                    fos.Close();
                }
            }
            return save;
        }

        public static byte[] LoadFileFeature(string pathname)
        {
            try
            {
                using (FileStream fileStream = new FileStream(pathname, FileMode.Open))
                {
                    int available = (int)fileStream.Length;
                    byte[] buffer = new byte[available];
                    int ret = fileStream.Read(buffer, 0, available);
                    if (ret != available)
                    {
                        return null;
                    }
                    return buffer;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                return null;
            }
        }

        public static string SaveFile(string filePath, byte[] buffer, int len)
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    fileStream.Write(buffer, 0, len);
                }
                return filePath;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                return null;
            }
        }
    }
}

