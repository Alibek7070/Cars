namespace Cars2.Shared
{
    public class GetPaginationDto<T>
    {
        public List<T> Items { get; set; }
        public int Count { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public GetPaginationDto() { }

        public GetPaginationDto(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            Count = count;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
    }
}
