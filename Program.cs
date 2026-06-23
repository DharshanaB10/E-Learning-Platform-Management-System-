using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Course> courses = new List<Course>();

        // Programming Courses
        courses.Add(new ProgrammingCourse(
            101, "C# Fundamentals", 40, 5000, "C#"));

        courses.Add(new ProgrammingCourse(
            102, "Python Programming", 35, 4500, "Python"));

        // Language Courses
        courses.Add(new LanguageCourse(
            201, "Spoken English", 30, 3000, "English"));

        courses.Add(new LanguageCourse(
            202, "Japanese Basics", 45, 6000, "Japanese"));

        // Design Courses
        courses.Add(new DesignCourse(
            301, "Graphic Design", 25, 4000, "Photoshop"));

        courses.Add(new DesignCourse(
            302, "UI/UX Design", 50, 7000, "Figma"));

        // Display Details
        foreach (Course course in courses)
        {
            course.DisplayCourseDetails();
        }
    }
}