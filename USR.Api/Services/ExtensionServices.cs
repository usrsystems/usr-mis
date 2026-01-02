namespace USR.Api.Services
{
    public static class ExtensionServices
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
