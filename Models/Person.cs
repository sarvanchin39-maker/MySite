namespace MySite.Models;
public class Person
{
public string FullName { get; set; } = "";
public string FullNameKhmer { get; set; } = "";
public string Title { get; set; } = "";
public string Summary { get; set; } = "";
public string PhotoFile { get; set; } = "photo.jpg";
public string Email { get; set; } = "";
public string Phone { get; set; } = "";
public string Address { get; set; } = "";
public string Telegram { get; set; } = "";
public List<string> Interests { get; set; } = new();
public List<string> Skills { get; set; } = new();
public List<ResumeItem> Education { get; set; } = new();
}