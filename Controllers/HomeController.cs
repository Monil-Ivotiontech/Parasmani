using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Parasmani.Models;

namespace Parasmani.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public static readonly List<CourseViewModel> CourseList = new()
    {
        new CourseViewModel
        {
            Standard = "Standard 8",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-lightbulb",
            Description = "Concept-building classes in Maths and Science that strengthen fundamentals for the higher standards ahead."
        },
        new CourseViewModel
        {
            Standard = "Standard 9",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-calculator",
            Description = "Structured practice in Maths and Science with regular tests to build accuracy and speed."
        },
        new CourseViewModel
        {
            Standard = "Standard 10",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-award",
            Description = "Board-exam focused Maths and Science coaching with previous-year papers and thorough revision."
        },
        new CourseViewModel
        {
            Standard = "Standard 11",
            Title = "Chemistry & Biology",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "In-depth coverage of the Std 11 Chemistry and Biology syllabus with regular problem-solving and diagram practice."
        },
        new CourseViewModel
        {
            Standard = "Standard 12",
            Title = "Chemistry & Biology",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "Complete Std 12 board syllabus with previous-year paper practice, numericals and revision test series."
        },
        new CourseViewModel
        {
            Standard = "Std 11 & 12",
            Title = "NEET Foundation",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "Integrated board + NEET batch combining Chemistry and Biology with regular mock tests and performance tracking."
        },
    };

    public static readonly List<FacultyViewModel> FacultyList = new()
    {
        new FacultyViewModel { Name = "Neel Sir", Subject = "Chemistry", Qualification = "M.Sc Chemistry", Experience = "Std 11-12 Science stream faculty", Initials = "NS" },
        new FacultyViewModel { Name = "Riddhi Mam", Subject = "Biology & Science", Qualification = "M.Sc Biology, B.Ed", Experience = "Std 8-12 Biology & Science faculty", Initials = "RM" },
    };

    public static readonly List<TestimonialViewModel> Testimonials = new()
    {
        new TestimonialViewModel { Name = "Priya Mehta", Batch = "Std 12 - Batch 2025", Quote = "Neel Sir's Chemistry classes made even the toughest organic reactions easy to remember. Scored 96% in boards!", Rating = 5 },
        new TestimonialViewModel { Name = "Arjun Patel", Batch = "Std 12 - Batch 2025", Quote = "Riddhi Mam's Biology diagrams and revision notes here are unmatched. Cleared NEET with a great rank.", Rating = 5 },
        new TestimonialViewModel { Name = "Sneha Desai", Batch = "Std 9 - Batch 2026", Quote = "Small batches, personal attention and weekly tests keep me on track every single week.", Rating = 5 },
    };

    public static readonly List<ResultHighlightViewModel> ResultList = new()
    {
        new ResultHighlightViewModel { Name = "Priya Mehta", Achievement = "Std 12 Science Topper", Year = "2025", Percentage = "96.4%" },
        new ResultHighlightViewModel { Name = "Arjun Patel", Achievement = "NEET Qualified - AIR 842", Year = "2025", Percentage = "" },
        new ResultHighlightViewModel { Name = "Dhruvi Shah", Achievement = "Std 10 School Topper", Year = "2025", Percentage = "98.2%" },
        new ResultHighlightViewModel { Name = "Kunal Rana", Achievement = "Std 12 Biology - 99/100", Year = "2024", Percentage = "" },
    };

    public static readonly List<StatViewModel> Stats = new()
    {
        new StatViewModel { Value = "15+", Label = "Years of Excellence", Icon = "bi-calendar3" },
        new StatViewModel { Value = "2000+", Label = "Students Mentored", Icon = "bi-people" },
        new StatViewModel { Value = "98%", Label = "Board Pass Rate", Icon = "bi-graph-up-arrow" },
        new StatViewModel { Value = "Class 8-12", Label = "Grades Covered", Icon = "bi-mortarboard-fill" },
    };

    public const string InstituteAddress = "Freniben Desai Marg, near Hiral Complex, Ashoknagar Society, Bhatta, Paldi, Ahmedabad";
    public const string InstitutePhone = "+91 98765 43210";
    public const string InstituteTimings = "Monday - Saturday: 9:00 AM - 9:00 PM";

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Courses()
    {
        return View(CourseList);
    }

    public IActionResult Faculty()
    {
        return View(FacultyList);
    }

    public IActionResult Results()
    {
        return View(ResultList);
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactMessageViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactMessageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _logger.LogInformation("Contact enquiry received from {Name} ({Phone})", model.Name, model.Phone);
        TempData["ContactSuccess"] = $"Thank you, {model.Name}! We have received your enquiry and will contact you shortly.";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
