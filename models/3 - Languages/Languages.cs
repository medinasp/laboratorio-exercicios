public class Languages
{
    public List<string>? LanguagesStudent { get; set; }

    public List<string>? LanguagesTeacher { get; set; }

    public void AddLanguageStudent(string language)
    {
        if (string.IsNullOrEmpty(language))
            throw new ArgumentException("A linguagem não pode ser nula ou vazia.");

        if (LanguagesStudent == null)
            LanguagesStudent = [];

        LanguagesStudent.Add(language);
    }

        public void AddLanguageTeacher(string language)
    {
        if (string.IsNullOrEmpty(language))
            throw new ArgumentException("A linguagem não pode ser nula ou vazia.");

        if (LanguagesTeacher == null)
            LanguagesTeacher = [];

        LanguagesTeacher.Add(language);
    }
    
}

public class LanguageTeacher : Languages
{
    public bool Teach (string languageToLearn)
    {

        if (LanguagesStudent != null && LanguagesTeacher != null &&
            !LanguagesStudent.Contains(languageToLearn) &&
            LanguagesTeacher.Contains(languageToLearn))
        {
            AddLanguageStudent(languageToLearn);

            Console.WriteLine($"Linguagem {languageToLearn} adicionada com sucesso.");

            return true;
        }

        Console.WriteLine($"O aluno já conhece a linguagem {languageToLearn} ou a linguagem não é válida.");

        return false;
    }   
}
