using AutoMapper;
using System;
using System.Security.Cryptography;
using System.Text;

namespace USR.Mobile.Extensions
{
    public static class EasyMd5
    {
        public static string Hash(string data)
        {
            using (var md5 = MD5.Create())
                return GetMd5Hash(md5.ComputeHash(Encoding.UTF8.GetBytes(data)));
        }

        private static string GetMd5Hash(byte[] data)
        {
            var sBuilder = new StringBuilder();
            for (var i = 0; i < data.Length; i++)
                sBuilder.Append(data[i].ToString("x2"));
            return sBuilder.ToString();
        }
        public static class AutoMapModel
        {
            public static TT AutoMapTo<T, TT>(T inputModel)
            {
                try
                {
                    var config = new MapperConfiguration(cfg => {
                        cfg.CreateMap<T, TT>();
                    });
                    IMapper iMapper = config.CreateMapper();
                    return iMapper.Map<T, TT>(inputModel);
                }
                catch (Exception ex)
                {
                    return default(TT);
                }
            }
        }
    }
}