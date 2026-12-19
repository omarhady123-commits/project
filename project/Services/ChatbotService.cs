using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Services;

public class ChatbotService
{
    private readonly ApplicationDbContext _context;

    public ChatbotService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatbotResponse> GetResponseAsync(string message, string? userId, bool isAdmin)
    {
        var msg = message.ToLower();
        var response = new ChatbotResponse();

        // 1. Navigation & Basic FAQ
        if (msg.Contains("hello") || msg.Contains("hi") || msg.Contains("hey"))
        {
            response.Text = "Hello! I'm your Bookly Assistant. How can I help you today?";
            response.Suggestions.AddRange(new[] { "View Appointments", "My Bookings", "How to book?" });
            return response;
        }

        if (msg.Contains("how to book") || msg.Contains("how do i book"))
        {
            response.Text = "To book an appointment, go to the 'Appointments' page, find a session that suits you, and click 'Book Now'. If it's full, you can join the waitlist!";
            response.Suggestions.Add("View Appointments");
            return response;
        }

        // 2. Appointment Queries
        if (msg.Contains("available") || msg.Contains("show appointment") || msg.Contains("upcoming"))
        {
            var upcoming = await _context.Appointments
                .Include(a => a.Category)
                .Where(a => a.IsAvailable && a.Date >= DateOnly.FromDateTime(DateTime.Now))
                .OrderBy(a => a.Date)
                .Take(3)
                .ToListAsync();

            if (upcoming.Any())
            {
                response.Text = "Here are some upcoming available appointments:";
                foreach (var a in upcoming)
                {
                    response.Text += $"\n- {a.Title} ({a.Category?.Name}) on {a.Date.ToShortDateString()} at {a.Time}";
                }
                response.Suggestions.Add("View All Appointments");
            }
            else
            {
                response.Text = "I couldn't find any upcoming available appointments right now.";
            }
            return response;
        }

        // 3. Category Queries
        if (msg.Contains("category") || msg.Contains("categories"))
        {
            var cats = await _context.Categories.Where(c => c.IsActive).Select(c => c.Name).ToListAsync();
            response.Text = "We offer appointments in the following categories: " + string.Join(", ", cats);
            response.Suggestions.Add("Filter by Category");
            return response;
        }

        // 4. User Specific Queries (Requires Login)
        if (!string.IsNullOrEmpty(userId))
        {
            if (msg.Contains("my booking") || msg.Contains("my appointments"))
            {
                var bookings = await _context.Bookings
                    .Include(b => b.Appointment)
                    .Where(b => b.UserId == userId)
                    .OrderByDescending(b => b.BookingDate)
                    .Take(3)
                    .ToListAsync();

                if (bookings.Any())
                {
                    response.Text = "Here are your recent bookings:";
                    foreach (var b in bookings)
                    {
                        response.Text += $"\n- {b.Appointment?.Title}: {b.Status}";
                    }
                    response.Suggestions.Add("Go to Dashboard");
                }
                else
                {
                    response.Text = "You don't have any bookings yet. Would you like to see available appointments?";
                    response.Suggestions.Add("View Appointments");
                }
                return response;
            }

            if (msg.Contains("waitlist"))
            {
                var waitlists = await _context.Waitlists
                    .Include(w => w.Appointment)
                    .Where(w => w.UserId == userId && w.Status == "Waiting")
                    .ToListAsync();

                if (waitlists.Any())
                {
                    response.Text = $"You are currently on the waitlist for {waitlists.Count} appointment(s).";
                    foreach (var w in waitlists)
                    {
                        response.Text += $"\n- {w.Appointment?.Title}";
                    }
                }
                else
                {
                    response.Text = "You are not currently on any waitlists.";
                }
                return response;
            }
        }
        else if (msg.Contains("my booking") || msg.Contains("my status") || msg.Contains("waitlist"))
        {
            response.Text = "Please log in to see your personal bookings and waitlist status.";
            response.Suggestions.Add("Login");
            return response;
        }

        // 5. Fallback
        response.Text = "I'm not sure I understand. I can help you find appointments, check your bookings, or answer questions about the platform. Try asking 'Show available appointments'.";
        response.Suggestions.AddRange(new[] { "View Appointments", "Help", "Contact Support" });
        return response;
    }
}

public class ChatbotResponse
{
    public string Text { get; set; } = string.Empty;
    public List<string> Suggestions { get; set; } = new List<string>();
}
