using GitHubUserActivity;

if (args.Length == 0)
{
    Console.WriteLine("Lütfen bir GitHub kullanıcı adı girin.");
    return;
}
string username = args[0];
Console.WriteLine($"{username} için veriler çekiliyor...");

var service = new GitHubApiService();

var events = await service.GetUserActivity(username);

if (events.Count == 0)
{
    Console.WriteLine("Hiçbir aktivite bulunamadı veya kullanıcı hatalı.");
    return;
}
foreach (var ev in events)
{
    string action;

    switch (ev.Type)
    {
        case "PushEvent":
            action = "Pushed commits to";
            break;
        case "IssuesEvent":
            action = "Opened a new issue in";
            break;
        case "WatchEvent":
            action = "Starred";
            break;
        case "PullRequestEvent":
            action = "Opened a Pull Request in";
            break;
        case "CreateEvent":
            action = "Created a repository/branch in";
            break;
        default:
            action = $"{ev.Type} in"; // Bilmediğimiz bir olay tipi gelirse
            break;
    }

    Console.WriteLine($"- {action} {ev.Repo.Name}");
}