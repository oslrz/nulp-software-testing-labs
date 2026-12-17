# Автоматизоване тестування ПЗ

Лабораторні роботи №1–4. Для робіт №1, №2 та №4 використано варіант 23. Робота №3 має спільне завдання для всіх варіантів.

| Робота | Сценарій | Інструменти |
| --- | --- | --- |
| №1 | Тестування `InsertSymbol` і `IsOperator` калькулятора | NUnit, SQL Server LocalDB, Coverlet |
| №2 | Додавання товарів у кошик SauceDemo як `standard_user` | Selenium, SpecFlow, NUnit |
| №3 | CRUD для Restful Booker і перевірка Open-Meteo | RestSharp, SpecFlow, NUnit |
| №4 | Послідовні HTTP-запити до головної сторінки ALLO | Apache JMeter |

## Запуск

Виконуйте команди з папки відповідної лабораторної роботи.

### №1. Модульні тести калькулятора

Потрібні Windows, .NET 10 SDK, SQL Server LocalDB і `sqlcmd`. Скрипт створює базу `CalculatorLab23` та заповнює таблиці тестовими даними.

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -b -f 65001 -i Seed.sql
dotnet test --settings Coverage.runsettings --collect "XPlat Code Coverage"
```

### №2. SauceDemo

Потрібні .NET 10 SDK, Chrome і мережевий доступ. Selenium Manager підбирає ChromeDriver. Якщо відповідний драйвер встановлено вручну, задайте шлях до його папки у змінній `CHROMEDRIVER_DIRECTORY`.

```powershell
dotnet test
```

### №3. Restful Booker і Open-Meteo

Потрібні .NET 10 SDK і мережевий доступ. Тест CRUD використовує ідентифікатор бронювання, створеного в межах сценарію.

```powershell
dotnet test
```

### №4. JMeter

План перевірено в Apache JMeter 5.6.3 з Java 21. Він послідовно надсилає п’ять запитів з одного потоку. Команда зберігає результати в нову папку запуску.

```powershell
$run = Join-Path 'results' (Get-Date -Format 'yyyyMMdd-HHmmss-fff')
New-Item -ItemType Directory -Path $run -Force | Out-Null
jmeter -n -t AlloBaseline.jmx -l "$run/samples.csv" -j "$run/jmeter.log" -e -o "$run/dashboard"
```

