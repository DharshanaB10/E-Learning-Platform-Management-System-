class DesignCourse : Course
{
    public string DesignTool { get; set; }

    public DesignCourse(int courseId, string courseTitle,
        int duration, double courseFee, string designTool)
        : base(courseId, courseTitle, duration, courseFee)
    {
        DesignTool = designTool;
    }

    public override void DisplayCourseDetails()
    {
        Console.WriteLine(" Design Course ");
        base.DisplayCourseDetails();
        Console.WriteLine($"Design Tool : {DesignTool}");
        Console.WriteLine();
    }
}