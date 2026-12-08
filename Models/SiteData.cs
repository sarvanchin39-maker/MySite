namespace MySite.Models;
public static class SiteData
{
public static Person Me { get; } = new Person
{
FullName = "Sar Vanchin",
FullNameKhmer = "ស​​​​ វណ្ណជីន",
Title = "Year 3 IT student, Chenla University",
Summary = "I am learning to build websites with ASP.NET Core Razor Pages.",
Email = "sarvanchin39@gmail.com",
Phone = "0967199927",
Address = "Phnom Penh",
Telegram = "@SarVanchin",
Interests = new List<string> { "Web design", "Football", "Reading about technology" },
Skills = new List<string> { "HTML", "CSS", "C#", "Razor Pages", "C++", "Java","MySql" },
Education = new List<ResumeItem>
{
new ResumeItem { Years = "2024 - now", Title = "Bachelor of IT", Place = "Royal University of Phnom Penh" },
new ResumeItem { Years = "2024 - now", Title = "Bachelor of IT", Place = "Chenla University" },
new ResumeItem { Years = "2020 - 2024", Title = "High school", Place = "Takeo" }
}
};
}