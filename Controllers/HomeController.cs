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
            Title = "JEE / NEET / GUJCET Foundation",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "Integrated board + competitive exam batch for JEE, NEET and GUJCET, combining Chemistry and Biology with regular mock tests and performance tracking."
        },
    };

    public static readonly List<FacultyViewModel> FacultyList = new()
    {
        new FacultyViewModel { Name = "Dr. Neel Sir", Subject = "Chemistry", Qualification = "PhD, M.Sc Chemistry", Experience = "Std 11-12 Science stream faculty", Initials = "NS" },
        new FacultyViewModel { Name = "Riddhi Mam", Subject = "Biology & Science", Qualification = "M.Sc Biology, B.Ed", Experience = "Std 8-12 Biology & Science faculty", Initials = "RM" },
    };

    public static readonly List<TestimonialViewModel> Testimonials = new()
    {
        new TestimonialViewModel { Name = "Priya Mehta", Batch = "Std 12 - Batch 2025", Quote = "Dr. Neel Sir's Chemistry classes made even the toughest organic reactions easy to remember. Scored 96% in boards!", Rating = 5 },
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

    public const string InstituteAddress = "Shree Sahjananand Plaza, Freniben Desai Marg, near Hiral Complex, Ashoknagar Society, Bhatta, Paldi, Ahmedabad, Gujarat 380007";
    public const string InstitutePhone = "+91 80004 56649";
    public const string InstituteTimings = "Monday - Saturday: 7:00 AM - 10:00 PM, Sunday: 9:00 AM - 1:00 PM";

    // Verified from the institute's Google listing (link supplied by the institute).
    public const string GoogleReviewsUrl = "https://share.google/nVoyRhrPSC99Gdsww";
    public const double GoogleRating = 4.9;
    public const int GoogleReviewCount = 180;
    public const string WhatsAppEnquiryUrl = "https://wa.me/918000456649?text=Hello%20Parasmani%20Classes%2C%20I%20want%20to%20enquire%20about%20admission%2Fcourses.";

    public static readonly List<GoogleReviewViewModel> GoogleReviews = new()
    {
        new GoogleReviewViewModel { ReviewerName = "Ankita Shah", Rating = 5, RelativeDate = "2 months ago", Text = "The best class ever !! Teaching is very good, all teachers are very friendly and the environment is also amazing. It is a great class for std 11 and 12 science. It also has best board exam results. I highly recommend to join this class." },
        new GoogleReviewViewModel { ReviewerName = "rashid shaikh", Rating = 5, RelativeDate = "4 months ago", Text = "Very good teachers and staff. They give personal attention to every student. Best for 11-12 science board and GUJCET/NEET/JEE preparation. Highly recommend" },
        new GoogleReviewViewModel { ReviewerName = "Hitesh Makwana", Rating = 5, RelativeDate = "4 months ago", Text = "I highly recommend this class. My child is studying here and his performance has improved a lot. The teachers are very caring and they give personal attention to each student. The environment is good for learning. Best class for 11th and 12th science students in Paldi, Ahmedabad" },
        new GoogleReviewViewModel { ReviewerName = "tathya patel", Rating = 5, RelativeDate = "4 months ago", Text = "One of the best classes for Science students! The faculty is experienced, supportive, and always ready to clear doubts. Regular tests and personal attention make a big difference. Highly recommended for Class 11-12 Board, GUJCET, NEET & JEE preparation." },
        new GoogleReviewViewModel { ReviewerName = "Krishiv Shah", Rating = 5, RelativeDate = "4 months ago", Text = "Best teachers all faculties are nice & very helpful" },
        new GoogleReviewViewModel { ReviewerName = "Deep Patel", Rating = 5, RelativeDate = "4 months ago", Text = "Best classes in paldi" },
    };

    public static readonly List<GalleryPhotoViewModel> GalleryPhotos = new()
    {
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/students-group-photo.jpg", Title = "Our Students", Caption = "Parasmani students together with Dr. Neel Sir", AltText = "Large group photo of Parasmani Classes students wearing Neel Sir caps" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-students-writing.jpg", Title = "Inside the Classroom", Caption = "Students focused during class", AltText = "Parasmani students writing and studying at desks in a classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-test-practice.jpg", Title = "Test Practice", Caption = "Regular tests keep students exam-ready", AltText = "Parasmani students writing a test in a classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year.jpg", Title = "Student of the Year", Caption = "GSEB Class 10 topper - Science 98, S.Maths 98", AltText = "Parasmani GSEB Class 10 student of the year poster, Science 98 and S.Maths 98" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-science-speciality.jpg", Title = "Our Speciality", Caption = "Focused Maths & Science teaching by Dr. Neel Sir", AltText = "Parasmani Classes poster about Maths and Science speciality" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-with-student.jpg", Title = "Personal Attention", Caption = "Personal attention from Dr. Neel Sir", AltText = "Dr. Neel Sir guiding a student at a study desk" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-topper-bindi-shah.jpg", Title = "Science Topper", Caption = "Bindi Shah - 100/100 in Std 10 Science", AltText = "Bindi Shah Std 10 Science 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-topper-shah-punya.jpg", Title = "Maths Topper", Caption = "Shah Punya - 100/100 in Std 10 Maths", AltText = "Shah Punya Std 10 Maths 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-yashvi.jpg", Title = "Student of the Year", Caption = "Yashvi Shah - Science 99, Std Maths 95", AltText = "Yashvi Shah student of the year poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/board-science-results-2024-25.jpg", Title = "Board Results 2024-25", Caption = "Std 10 Science results 2024-25", AltText = "Parasmani Std 10 Science board results 2024-25 list" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/chemistry-topper-grade11.jpg", Title = "Chemistry Achiever", Caption = "Grade XI Chemistry achiever - 48/50", AltText = "Grade XI Chemistry achiever Dhruv Khatri 48 out of 50" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-achiever-jinay.jpg", Title = "Maths Achiever", Caption = "Jinay - 79/80 in Class 9 Maths", AltText = "Jinay Class 9 CBSE Maths achiever 79 out of 80" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/parasmani-parivaar-christmas.jpg", Title = "Parasmani Parivaar", Caption = "Parasmani Parivaar celebrations", AltText = "Parasmani Parivaar Christmas celebration with teachers and students" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-farewell-class.jpg", Title = "Dr. Neel Sir with Students", Caption = "Dr. Neel Sir with his Std 10 batch", AltText = "Dr. Neel Sir addressing a classroom of Parasmani students" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/board-exam-paper-writing.jpg", Title = "Board Exam Practice", Caption = "Board exam paper-writing practice", AltText = "Parasmani students writing papers during board exam preparation" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-teaching-equation.jpg", Title = "Learning with Dr. Neel Sir", Caption = "Learning with Dr. Neel Sir", AltText = "Dr. Neel Sir teaching a quadratic equation at the digital board" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/students-entering-classroom.jpg", Title = "Our Students, Our Pride", Caption = "Our students, our pride - 100/100, year after year", AltText = "Parasmani girl students seated in the classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-anshi-doshi.jpg", Title = "Student of the Year", Caption = "Student of the Year - Anshi Doshi (Science 98, Maths 98)", AltText = "Student of the Year Anshi Doshi Science 98 Standard Maths 98" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-whiteboard-explaining.jpg", Title = "Explaining on the Board", Caption = "Dr. Neel Sir explaining on the digital board", AltText = "Dr. Neel Sir explaining triangle geometry on the digital board to students" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-explaining-to-class.jpg", Title = "Explaining to the Class", Caption = "Dr. Neel Sir explaining concepts to the class", AltText = "Dr. Neel Sir standing before the whiteboard explaining to seated students" },
    };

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

    public IActionResult Gallery()
    {
        return View(GalleryPhotos);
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

        _logger.LogInformation("Contact enquiry from {Name} ({Standard}) handed to WhatsApp", model.Name, model.Standard);

        // There is no mailbox/database behind this form yet, so hand the enquiry
        // straight to the institute's WhatsApp instead of only logging it.
        // The visitor confirms by pressing Send in WhatsApp.
        var lines = new List<string>
        {
            "Hello Parasmani Classes, I want to book a free demo class.",
            $"Name: {model.Name.Trim()}",
            $"Phone: {model.Phone.Trim()}",
            $"Standard: {model.Standard.Trim()}"
        };
        if (!string.IsNullOrWhiteSpace(model.Email))
        {
            lines.Add($"Email: {model.Email.Trim()}");
        }
        if (!string.IsNullOrWhiteSpace(model.Message))
        {
            lines.Add($"Message: {model.Message.Trim()}");
        }

        var text = Uri.EscapeDataString(string.Join("\n", lines));
        return Redirect($"https://wa.me/918000456649?text={text}");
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
