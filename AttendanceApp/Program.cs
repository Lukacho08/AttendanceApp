using AttendanceApp;

AttendanceSystem attendance = new AttendanceSystem();

attendance.ForbiddenNameDetected += (sender, e) =>
{
    Console.WriteLine($"Warning: The name '{e.UserName}' is not allowed.");
    Console.WriteLine("Sending email to administration...");
};

attendance.Start();
        