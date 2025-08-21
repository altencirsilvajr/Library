namespace Library.Communication.Requests;

public class RequestRegisterBookJson
{
    public string Title { get; set; } = String.Empty;
    public string Author { get; set; } = String.Empty;
    public string Genre { get; set; } = String.Empty;
    public string Price { get; set; } = String.Empty;
    public int Stock { get; set; }
}