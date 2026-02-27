# BizSecureDemo22180072

## Описание
Учебен проект по „Информационна сигурност в бизнес приложенията". Демонстрира три вида уязвимости и техните корекции:

1. **IDOR** (Insecure Direct Object Reference) – достъп до чужди ресурси чрез промяна на ID
2. **Stored XSS** – съхранен злонамерен скрипт, изпълняван в браузъра на други потребители
3. **Brute Force** – многократни опити за налучкване на парола без ограничения

## Технологии
- .NET 8 + ASP.NET Core MVC
- Entity Framework Core (SQL Server / LocalDB)
- Bootstrap 5
- Cookie Authentication

## Как се стартира
1. Уверете се, че имате .NET 8 SDK и SQL Server LocalDB
2. Настройте connection string в User Secrets:
   ```
   dotnet user-secrets set "ConnectionStrings:Default" "Server=(localdb)\MSSQLLocalDB;Database=BizSecureDemoDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```
3. Стартирайте: `dotnet run`
4. Отворете: http://localhost:5137

## Автор
Факултетен номер: 22180072
