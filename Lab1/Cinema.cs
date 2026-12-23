// Класс для хранения языка озвучки
public class Audio
{
    public string Language;
    public Audio(string language) { Language = language; }
}

// Класс для хранения языка субтитров
public class Subtitles
{
    public string Language;
    public Subtitles(string language) { Language = language; }
}

// Одна фабрика создаёт сразу пару для выбранного языка.
public interface IMovieFactory
{
    Audio CreateAudio();
    Subtitles CreateSubtitles();
}

// Фабрика для создания русской озвучки и субтитров
public class RussianFactory : IMovieFactory
{
    public Audio CreateAudio() { return new Audio("Русский"); }
    public Subtitles CreateSubtitles() { return new Subtitles("Русский"); }
}

// Фабрика для создания английской озвучки и субтитров
public class EnglishFactory : IMovieFactory
{
    public Audio CreateAudio() { return new Audio("Английский"); }
    public Subtitles CreateSubtitles() { return new Subtitles("Английский"); }
}