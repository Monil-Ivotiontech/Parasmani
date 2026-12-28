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
    public const int GoogleReviewCount = 179;
    public const string WhatsAppEnquiryUrl = "https://wa.me/918000456649?text=Hello%20Parasmani%20Classes%2C%20I%20want%20to%20enquire%20about%20admission%2Fcourses.";

    public static readonly List<GoogleReviewViewModel> GoogleReviews = new()
    {
        new GoogleReviewViewModel { ReviewerName = "Jiya Thakkar", Rating = 5, RelativeDate = "6 days ago", Text = "Parasmani Classes is one of the best coaching institutes I’ve experienced. The teachers are highly experienced, supportive, and explain every concept in a very clear and easy-to-understand manner. They pay personal attention to each student and are always ready to clear doubts, no matter how many times you ask. The study material is well-organized, regular tests help in improving performance, and the overall learning environment is very positive and motivating. I’ve seen a noticeable improvement in my understanding and confidence after joining Parasmani Classes. Highly recommended for students who want strong concepts and good results!" },
        new GoogleReviewViewModel { ReviewerName = "Ankita Shah", Rating = 5, RelativeDate = "3 months ago", Text = "My son krishiv is going to parasmani classes and I am very much satisfied. All faculties are taking personal interest in teaching. The way of teaching, regular tests, assignments, worksheets etc everything is well managed. The students are individually paid attention. I think it's a best class of Paldi area." },
        new GoogleReviewViewModel { ReviewerName = "rashid ansari", Rating = 5, RelativeDate = "a year ago", Text = "My experience with Parasmani classes has been very positive. The teachers are knowledgeable, supportive, and genuinely care about the student's progress. They explain concepts clearly and make learning enjoyable. Regular tests and personalized attention help track and improve performance. The study material is well-organized and covers the syllabus thoroughly. The atmosphere is motivating and encourages students to do their best. Overall, I highly recommend Parasmani classes for anyone looking for quality education and personal attention." },
        new GoogleReviewViewModel { ReviewerName = "Hitesh Soni", Rating = 5, RelativeDate = "a year ago", Text = "Dear Parasmani Classes Team, I wanted to take a moment to express my heartfelt gratitude for the excellent education and support you have provided to my child. Your dedication and commitment to fostering a positive learning environment have made a significant impact on his academic journey. The personalized attention and innovative teaching methods at Parasmani Classes have greatly enhanced his understanding and enthusiasm for learning. I appreciate the regular updates and open communication, which keep me informed about his progress and areas for improvement. Thank you for your hard work and for being such an integral part of my child's educational development. I highly recommend Parasmani Classes to any parent seeking quality education for their children." },
        new GoogleReviewViewModel { ReviewerName = "Shaurya Parmar", Rating = 5, RelativeDate = "a year ago", Text = "Best institute for science students. All teachers are very polite and nice. They are explaining each and every topic in detail in a easy manner. They take regular tests and make us practice a lot in every chapter. Best class in area for JEE NEET and BOARDS" },
        new GoogleReviewViewModel { ReviewerName = "Aayush Shah", Rating = 5, RelativeDate = "2 years ago", Text = "I have been studying at Parasmani since class 8th and I have never come across such good teachers like Paras Sir and Mani Ma'am and their teaching style is amazing. If you are studying science stream then Parasmani is the best." },
    };

    public static readonly List<GalleryPhotoViewModel> GalleryPhotos = new()
    {
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/students-group-photo.jpg", Title = "Our Students", Caption = "Parasmani students together with Dr. Neel Sir", AltText = "Large group photo of Parasmani Classes students wearing Neel Sir caps" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-students-writing.jpg", Title = "Inside the Classroom", Caption = "Students focused during class", AltText = "Parasmani students writing and studying at desks in a classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-energy.jpg", Title = "Classroom Energy", Caption = "A lively Parasmani classroom", AltText = "Parasmani students enjoying in the classroom with Dr Neel Sir" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year.jpg", Title = "Student of the Year", Caption = "GSEB Class 10 topper - Science 98, S.Maths 98", AltText = "Parasmani GSEB Class 10 student of the year poster, Science 98 and S.Maths 98" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-science-speciality.jpg", Title = "Our Speciality", Caption = "Focused Maths & Science teaching by Dr. Neel Sir", AltText = "Parasmani Classes poster about Maths and Science speciality" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-students-whiteboard.jpg", Title = "Personal Attention", Caption = "Personal attention from Dr. Neel Sir", AltText = "Dr. Neel Sir with students in front of the whiteboard" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-topper-bindi-shah.jpg", Title = "Science Topper", Caption = "Bindi Shah - 100/100 in Std 10 Science", AltText = "Bindi Shah Std 10 Science 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-topper-shah-punya.jpg", Title = "Maths Topper", Caption = "Shah Punya - 100/100 in Std 10 Maths", AltText = "Shah Punya Std 10 Maths 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-yashvi.jpg", Title = "Student of the Year", Caption = "Yashvi Shah - Science 99, Std Maths 95", AltText = "Yashvi Shah student of the year poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/board-science-results-2024-25.jpg", Title = "Board Results 2024-25", Caption = "Std 10 Science results 2024-25", AltText = "Parasmani Std 10 Science board results 2024-25 list" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/chemistry-topper-grade11.jpg", Title = "Chemistry Achiever", Caption = "Grade XI Chemistry achiever - 48/50", AltText = "Grade XI Chemistry achiever Dhruv Khatri 48 out of 50" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-achiever-jinay.jpg", Title = "Maths Achiever", Caption = "Jinay - 79/80 in Class 9 Maths", AltText = "Jinay Class 9 CBSE Maths achiever 79 out of 80" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/parasmani-parivaar-christmas.jpg", Title = "Parasmani Parivaar", Caption = "Parasmani Parivaar celebrations", AltText = "Parasmani Parivaar Christmas celebration with teachers and students" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-digital-board-teaching.jpg", Title = "Teaching on the Digital Board", Caption = "Dr. Neel Sir explaining trigonometry on the digital board", AltText = "Dr. Neel Sir explaining trigonometry formulae on the digital board" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-students-studying.jpg", Title = "Students in Class", Caption = "Students learning in the Parasmani classroom", AltText = "Parasmani students writing at desks in the classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-100-samvid-shah.jpg", Title = "100/100 in Science", Caption = "Samvid Shah - 100/100 in Std 10 Science", AltText = "Samvid Shah Student of the Year Science 100 out of 100" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-nishra-shah.jpg", Title = "Student of the Year", Caption = "Student of the Year - Nishra Shah (Science 98/100)", AltText = "Student of the Year Nishra Shah Science 98 out of 100" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/chemistry-topper-dhyan-vazir.jpg", Title = "Chemistry Topper", Caption = "Dhyan Vazir - Chemistry 48/50, Class XI", AltText = "Dhyan Vazir Class XI Chemistry topper 48 out of 50" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-maths-topper-heny-thakarar.jpg", Title = "Maths & Science Topper", Caption = "Heny Thakarar - Maths & Science 39/40", AltText = "Heny Thakarar Class 10 CBSE Maths and Science 39 out of 40" },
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
