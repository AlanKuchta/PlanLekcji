public class Lesson
{
    public string Subject { get; set; }
    public string Day { get; set; }
    public string Time { get; set; }

    public string DisplayText => $"{Day}, {Time} – {Subject}";
}
