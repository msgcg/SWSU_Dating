# Приложение для знакомств

Мобильное приложение для знакомств, разработанное на Xamarin.Forms для Android.

## Описание

Это приложение предоставляет платформу для знакомств, где пользователи могут создавать анкеты, просматривать профили других пользователей, отмечать понравившиеся анкеты и общаться через Telegram.

## Основные функции

- Регистрация и создание личной анкеты
- Просмотр анкет других пользователей
- Система лайков и взаимных симпатий
- Интеграция с Telegram для общения
- Фильтрация анкет по различным параметрам

## Технологии

- Xamarin.Forms
- C#
- SQL Server
- Telegram API

## Установка и настройка

1. Клонируйте репозиторий
2. Создайте файл `.env` в корневой папке проекта со следующим содержимым:
   ```
   DB_CONNECTION_STRING=Server=your_server;Database=your_database;User Id=your_username;Password=your_password
   DEFAULT_PHOTO_URL=https://example.com/default-photo.jpg
   README_URL=https://example.com/readme.pdf
   ```
3. Откройте решение в Visual Studio
4. Восстановите пакеты NuGet
5. Соберите и запустите проект

## Инструкции по сборке и запуску


### 1. Создание хранилища ключей (Keystore) для Android

Для подписи вашего Android-приложения вам потребуется keystore. Если у вас его нет, создайте новый, используя `keytool`:

```bash
keytool -genkey -v -keystore my-release-key.keystore -alias my_alias -keyalg RSA -keysize 2048 -validity 10000
```

В процессе создания вам будет предложено ввести пароль для keystore и для ключа, а также информацию о владельце. Запомните эти данные, они понадобятся для подписи приложения.

После создания переместите файл `my-release-key.keystore` в папку `SWSU_Dating.Android`.

### 2. Настройка проекта Android для подписи

Откройте файл `SWSU_Dating.Android\SWSU_Dating.Android.csproj` и найдите секцию `<PropertyGroup>` для конфигурации `Release`. Убедитесь, что пути к keystore, его псевдоним и пароли соответствуют вашим данным:

```xml
<PropertyGroup Condition="'$(Configuration)|$(Platform)'=='Release|AnyCPU'">
    <AndroidKeyStore>True</AndroidKeyStore>
    <AndroidSigningKeyStore>my-release-key.keystore</AndroidSigningKeyStore>
    <AndroidSigningStorePass>your_keystore_password</AndroidSigningStorePass>
    <AndroidSigningKeyAlias>my_alias</AndroidSigningKeyAlias>
    <AndroidSigningKeyPass>your_key_password</AndroidSigningKeyPass>
</PropertyGroup>
```

Замените `my-release-key.keystore`, `your_keystore_password`, `my_alias` и `your_key_password` на свои значения.

### 3. Сборка проекта


Для сборки проекта используйте Visual Studio или командную строку. Откройте решение `SWSU_Dating.sln` в Visual Studio и выберите конфигурацию `Release` для Android. Затем выполните сборку проекта.

Или используйте .NET CLI:

```bash
dotnet build SWSU_Dating.sln -c Release
```

### 4. Запуск приложения

После успешной сборки вы можете запустить приложение на эмуляторе или реальном устройстве через Visual Studio. Или установите APK-файл вручную, который будет находиться в папке `SWSU_Dating.Android\bin\Release`.

## Конфигурация

Для работы приложения необходимо настроить подключение к базе данных. Все конфиденциальные данные хранятся в файле `.env`, который не включается в репозиторий.

### Перенесенные данные

В процессе подготовки проекта к публикации следующие данные были перенесены в конфигурационные файлы:

1. **Строка подключения к базе данных** - перенесена в переменную `DB_CONNECTION_STRING` в файле `.env`
2. **URL для стандартного фото** - перенесен в переменную `DEFAULT_PHOTO_URL` в файле `.env`
3. **URL для документации** - перенесен в переменную `README_URL` в файле `.env`
4. **Данные для подписи Android-приложения** - заменены на плейсхолдеры в файле `SWSU_Dating.Android.csproj`

Разработчикам необходимо заменить эти значения на свои собственные перед сборкой и запуском проекта.

## Администрирование

В папке `Dating_ADMIN-master` находится административная панель для управления анкетами и пользователями.

## Лицензия

См. файл LICENSE.txt для получения информации о лицензии.