namespace USR.Essentials
{
    public static class IMapperExtensions
    {
        public static List<TDestination> MapList<TSource, TDestination>(this IMapper mapper, List<TSource> source)
        {
            return source.Select(x => mapper.Map<TDestination>(x)).ToList();
        }

        public static List<TDestination> EnhancedMapList<TSource, TDestination>(this IMapper mapper, List<TSource> source)
        {
            return mapper.Map<List<TDestination>>(source);
        }

        public static TT AutoMapTo<T, TT>(T inputModel)
        {
            try
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<T, TT>();
                });
                IMapper iMapper = config.CreateMapper();
                return iMapper.Map<T, TT>(inputModel);
            }
            catch (Exception)
            {
                return default(TT);
            }
        }
    }
}
