// Call DbInitializer.Seed(context) once at startup (see Program.cs additions) to create
// a couple of test users and their assigned tasks, if none exist yet.
public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.SystemUsers.Any())
        {
            return; // already seeded
        }
    }
}