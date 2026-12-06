# Apta5_Identity - 7-апта қорытынды жобасы

Бұл жоба ASP.NET Core MVC негізінде жасалған студенттерді басқару жүйесі. Жобада CRUD, Identity, рөлдер, іздеу, пагинация және файл жүктеу функциялары бар.

## Жүйелік талаптар
*   .NET 10.0 SDK (немесе оқытушы белгілеген нұсқа)
*   SQL Server (LocalDB)
*   Visual Studio 2022 (немесе оқытушы белгілеген нұсқа)

## Іске қосу қадамдары
1.  Жобаны Visual Studio-да ашыңыз.
2.  `appsettings.json` файлындағы `DefaultConnection` жолын тексеріңіз.
3.  Package Manager Console-да `Update-Database` командасын орындаңыз.
4.  Жобаны іске қосыңыз (F5).

## Конфигурация
*   Дерекқорға қосылу жолы `appsettings.json` файлындағы `ConnectionStrings:DefaultConnection` бөлімінде сақталады.
*   Admin email `appsettings.json` файлындағы `AdminSettings:AdminEmail` бөлімінде көрсетіледі.

## Миграция
*   Дерекқорды жаңарту үшін: `Update-Database`
*   Жаңа миграция жасау үшін: `Add-Migration <MigrationName>`

## Тесттік аккаунттар
*   **Admin:** `admin_new@test.kz` (құпия сөзді өзіңіз қоясыз)
*   **Student:** `student2@test.kz` (құпия сөзді өзіңіз қоясыз)

## Автор
Айдос Тұрысбек