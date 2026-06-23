class ProgrammingCourse : Course
{
    public string ProgrammingLanguage { get; set; }

    // Constructor Chaining using base keyword
    public ProgrammingCourse(int courseId, string courseTitle,
        int duration, double courseFee, string programmingLanguage)
        : base(courseId, courseTitle, duration, courseFee)
    {
        ProgrammingLanguage = programmingLanguage;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine(" Programming Course");
        base.DisplayCourseDetails();
        Console.WriteLine($"Programming Language : {ProgrammingLanguage}");
        Console.WriteLine();
    }
}