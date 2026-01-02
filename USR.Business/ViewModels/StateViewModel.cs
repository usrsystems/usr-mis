namespace USR.ViewModels
{
    public class StateViewModel<T>
    {
        public int Code { set; get; }
        public string Msg { set; get; }
        public T Data { set; get; }
        public int Count { set; get; }
    }
}