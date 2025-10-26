using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceApp
{
    internal class AttendanceSystem
    {
        public event EventHandler<ForbiddenNameEventArgs>? ForbiddenNameDetected;

        private List<string> forbiddenNames = new List<string> { "Jack", "Steven", "Matthew" };

        public void Start()
        {
            Console.Write("Enter your name: ");
            string? name = Console.ReadLine();

            if (name == null)
                return;

            if (forbiddenNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                OnForbiddenNameDetected(name);
            }
            else
            {
                Console.WriteLine($"Welcome, {name}!");
            }
        }

        protected virtual void OnForbiddenNameDetected(string name)
        {
            ForbiddenNameDetected?.Invoke(this, new ForbiddenNameEventArgs(name));
        }
    }
}
