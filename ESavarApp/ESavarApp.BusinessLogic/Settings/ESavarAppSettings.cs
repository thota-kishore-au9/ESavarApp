


namespace ESavarApp.BusinessLogic.Settings
{

    public class ESavarAppSettings
    {
        public SortOrderSettings SortOrders { get; set; } = new SortOrderSettings();

        public PagingSettings Paging { get; set; } = new PagingSettings();

        public Dictionary<string, string> DefaultSortFields { get; set; } = new();

        public Dictionary<string, List<string>> FilterFields { get; set; } = new();
    }

    public class SortOrderSettings
    {
        public string Ascending { get; set; } = "ascending";

        public string Descending { get; set; } = "descending";
    }

    public class PagingSettings
    {
        public int DefaultPageNumber { get; set; } = 1;

        public int DefaultPageSize { get; set; } = 10;

        public int MaxPageSize { get; set; } = 100;
    }
}
