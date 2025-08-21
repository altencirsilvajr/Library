namespace Library.Communication.Responses;

public class ResponseRegisterBookJson
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Author { get; set; } = String.Empty;
    public string Genre { get; set; } = String.Empty;
    public string Price { get; set; } = String.Empty;
    public int Stock { get; set; }
}