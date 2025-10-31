namespace ConsoleApp26;

internal struct Book
{

    public string Title { get; set; }
    public int Pages { get; set; } = 400;
    public Book()
    {
    }
    public bool IsLongBook()
    {
        if (Pages > 300) return true;
        else return false;

    }
}
