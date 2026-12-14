namespace LessonsProject;
public class RegularLesson
{
    public DateOnly Date { get; set; }
    public string AudienceName { get; set; } = string.Empty;
    public string ProfessorName { get; set; } = string.Empty;

    public virtual string GetInfo()
    {
        string info = $"Дата занятия - {LessonDateFormat.Format(Date)}\n" +
                      $"Аудитория - {AudienceName}\n" +
                      $"Имя преподавателя - {ProfessorName}";
        return info;
    }
}