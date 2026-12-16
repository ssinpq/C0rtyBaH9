using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var categoryByExtension = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    [".jpg"] = "Images",
    [".jpeg"] = "Images",
    [".png"] = "Images",
    [".gif"] = "Images",
    [".bmp"] = "Images",
    [".webp"] = "Images",
    [".svg"] = "Images",

    [".pdf"] = "Documents",
    [".doc"] = "Documents",
    [".docx"] = "Documents",
    [".xls"] = "Documents",
    [".xlsx"] = "Documents",
    [".ppt"] = "Documents",
    [".pptx"] = "Documents",
    [".txt"] = "Documents",
    [".rtf"] = "Documents",
    [".csv"] = "Documents",
    [".md"] = "Documents",

    [".mp3"] = "Music",
    [".wav"] = "Music",
    [".flac"] = "Music",
    [".aac"] = "Music",
    [".ogg"] = "Music",
    [".m4a"] = "Music",

    [".mp4"] = "Videos",
    [".avi"] = "Videos",
    [".mkv"] = "Videos",
    [".mov"] = "Videos",
    [".wmv"] = "Videos",
    [".webm"] = "Videos",

    [".zip"] = "Archives",
    [".rar"] = "Archives",
    [".7z"] = "Archives",
    [".tar"] = "Archives",
    [".gz"] = "Archives",

    [".exe"] = "Programs",
    [".msi"] = "Programs",
    [".dmg"] = "Programs",
    [".apk"] = "Programs"
};

string defaultDownloads = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    "Downloads"
);

Console.Write($"Введіть шлях до папки (Enter — використати '{defaultDownloads}'): ");
string? inputPath = Console.ReadLine()?.Trim('"').Trim();
string targetFolder = string.IsNullOrWhiteSpace(inputPath) ? defaultDownloads : inputPath;

if (!Directory.Exists(targetFolder))
{
    Console.WriteLine("Помилка: вказана папка не існує.");
    return;
}

string reportFileName = $"sort_report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
string reportPath = Path.Combine(targetFolder, reportFileName);

var logLines = new List<string>
{
    $"Звіт сортування папки: {targetFolder}",
    $"Дата і час: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
    new string('-', 60)
};

int movedCount = 0;

foreach (string filePath in Directory.GetFiles(targetFolder))
{
    string fileName = Path.GetFileName(filePath);

    if (string.Equals(filePath, reportPath, StringComparison.OrdinalIgnoreCase))
        continue;

    string ext = Path.GetExtension(filePath);
    string category = categoryByExtension.TryGetValue(ext, out string? foundCategory)
        ? foundCategory
        : "Other";

    string categoryDir = Path.Combine(targetFolder, category);
    Directory.CreateDirectory(categoryDir);

    string destinationPath = GetUniqueDestinationPath(categoryDir, fileName);
    File.Move(filePath, destinationPath);

    movedCount++;
    string entry = $"[{category}] {fileName} -> {Path.GetFileName(destinationPath)}";
    logLines.Add(entry);
    Console.WriteLine(entry);
}

logLines.Add(new string('-', 60));
logLines.Add($"Усього переміщено файлів: {movedCount}");

using (var writer = new StreamWriter(reportPath, append: false, encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
{
    foreach (string line in logLines)
    {
        writer.WriteLine(line);
    }
}

Console.WriteLine($"\nГотово! Переміщено файлів: {movedCount}.");
Console.WriteLine($"Звіт збережено у: {reportPath}");

static string GetUniqueDestinationPath(string targetDir, string fileName)
{
    string candidate = Path.Combine(targetDir, fileName);
    if (!File.Exists(candidate))
        return candidate;

    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
    string ext = Path.GetExtension(fileName);
    int counter = 1;

    do
    {
        string newName = $"{nameWithoutExt} ({counter}){ext}";
        candidate = Path.Combine(targetDir, newName);
        counter++;
    } while (File.Exists(candidate));

    return candidate;
}