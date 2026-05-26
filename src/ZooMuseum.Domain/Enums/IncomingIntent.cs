namespace ZooMuseum.Domain.Enums;

public enum IncomingIntent
{
    WelcomeGreeting,   // /start без параметра
    QrScan,            // /start?startapp=qr_XXX
    SearchPrompt,   // пользователь нажал кнопку "Поиск" — просим ввести название
    SpecimenSearch,    // текстовый поиск экспоната
    FreeQuestion,      // произвольный вопрос → AI
    ShowFaq,           // нажатие кнопки FAQ
    ContactStaff,      // нажатие "Связаться с сотрудником"
    Unknown
}
