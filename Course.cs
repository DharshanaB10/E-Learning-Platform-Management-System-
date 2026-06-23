using System;

class Course
{
    // Properties
    public int CourseId { get; set; }
    public string CourseTitle { get; set; }
    public int Duration { get; set; }
    public double CourseFee { get; set; }

    // Constructor
    public Course(int courseId, string courseTitle, int duration, double courseFee)
    {
        CourseId = courseId;
        CourseTitle = courseTitle;
        Duration = duration;
        CourseFee = courseFee;
    }

    // Virtual Method
    public virtual void DisplayCourseDetails()
    {
        Console.WriteLine($"Course ID      : {CourseId}");
        Console.WriteLine($"Course Title   : {CourseTitle}");
        Console.WriteLine($"Duration       : {Duration} Hours");
        Console.WriteLine($"Course Fee     : {CourseFee}");
    }
}