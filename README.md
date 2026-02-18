[к приложению.txt](https://github.com/user-attachments/files/25399040/default.txt)
1. Что вообще делает этот проект?
Это API для отслеживания версий программных продуктов.
Он умеет:

Хранить список продуктов (Roundcube, Asterisk и т.д.) в базе PostgreSQL.

Автоматически собирать информацию о новых версиях этих продуктов с GitHub.

Отдавать эти данные через удобные веб-адреса (эндпоинты).

2. Как с ним работать?
Всё общение с проектом происходит через HTTP-запросы.

Как открыть Swagger
Запусти проект (F5 в Visual Studio).

Открой браузер и перейди по адресу:
https://localhost:7107/swagger

Ты увидишь список доступных запросов.

3. Короткая шпаргалка:
Что нужно сделать	Куда идти в Swagger
Проверить БД	GET /api/TestDb/check
Посмотреть продукты	GET /api/Products
Заполнить версиями	POST /api/Test/collect-all
Посмотреть версии Roundcube	GET /api/products/1/versions
Посмотреть версии Asterisk	GET /api/products/2/versions
Посмотреть версии Joomla!	GET /api/products/3/versions
Посмотреть версии Pi-hole	GET /api/products/4/versions
Посмотреть версии Harbor	GET /api/products/5/versions
Если хочешь, можешь открыть любой из этих адресов прямо в браузере — тоже сработает.
