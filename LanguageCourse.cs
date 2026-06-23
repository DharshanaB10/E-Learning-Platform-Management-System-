class LanguageCourse : Course
{
    public string LanguageName { get; set; }

    public LanguageCourse(int courseId, string courseTitle,
        int duration, double courseFee, string languageName)
        : base(courseId, courseTitle, duration, courseFee)
    {
        LanguageName = languageName;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine(" Language Course");
        base.DisplayCourseDetails();
        Console.WriteLine($"Language Name : {LanguageName}");
        Console.WriteLine();
    }
}