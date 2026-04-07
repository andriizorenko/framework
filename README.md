# StudentMetaFramework

Міні-фреймворк імпорту та валідації даних на C# з використанням атрибутів і рефлексії.

## Структура

- `src/StudentMetaFramework.Core` — моделі, атрибути мапінгу, CSV-імпортер, атрибути валідації, валідатор.
- `src/StudentMetaFramework.App` — консольне демо: створення CSV, імпорт, валідація, логування, запуск міні-тестів.
- `tests/StudentMetaFramework.Tests` — простий атрибутний тест-раннер і тести.

## Що реалізовано

### Core
- Моделі `User` і `Product`.
- Атрибути мапінгу:
  - `MapColumnAttribute`
  - `IgnoreMapAttribute`
- Узагальнений CSV-імпортер `CsvImporter`.
- Атрибути валідації:
  - `RequiredValueAttribute`
  - `RangeValueAttribute`
  - `StringLengthValueAttribute`
- Узагальнений валідатор `ObjectValidator`.

### App
Сценарій:
1. створює демо-файли `users.csv` та `products.csv`, якщо їх ще немає;
2. запускає міні-тестовий фреймворк;
3. імпортує записи з CSV;
4. валідовує моделі;
5. виводить валідні/невалідні записи в консоль;
6. пише помилки валідації в `validation-errors.log`.

### Tests
- `TestClassAttribute`, `TestMethodAttribute`, `IgnoreTestAttribute`
- `MiniTestRunner`
- прості `AssertEx`
- тести на мапінг і валідацію

## Як працює

Шлях даних:

`CSV файл -> CsvImporter<T> -> об'єкти моделі -> ObjectValidator -> консоль / log`

## Приклади моделей

### User
- `Username`
- `Email`
- `Age`
- `IsAdult` — обчислювана властивість, ігнорується при мапінгу

### Product
- `Name`
- `Price`
- `Stock`
- `IsAvailable` — обчислювана властивість

## Коментарі по реалізації

- CSV-парсер тут спрощений: рядки діляться по комі, без підтримки складних quoted-полів.
- Якщо значення не конвертується (`abc` у числове поле), це потрапляє в список помилок імпорту.
- Валідація не прив'язана до конкретного типу, бо працює через reflection і базовий клас атрибутів.
- Міні-тестовий фреймворк також працює через reflection: шукає тестові класи та методи по атрибутах.

## Запуск

```bash
 dotnet build
 dotnet run --project src/StudentMetaFramework.App
```

## Що можна розширити

- підтримка JSON-імпорту;
- Regex-атрибут валідації;
- складні правила між властивостями;
- кращий CSV-парсер;
- більш зручні assert-методи;
- збереження окремого звіту по імпорту.
