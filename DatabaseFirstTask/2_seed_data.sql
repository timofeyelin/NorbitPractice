USE EducationDB;
GO
-- Заполнение таблицы данными
INSERT INTO TaskStatuses (Name) VALUES 
('В очереди'), ('В работе'), ('Выполнено'), ('Отменено');

INSERT INTO Projects (Name, Budget, CreatedAt) VALUES 
('Редизайн сайта', 100000.00, GETDATE()),
('Создание БД', 50000.00, GETDATE());

DECLARE @UserId1 UNIQUEIDENTIFIER = NEWID();
DECLARE @UserId2 UNIQUEIDENTIFIER = NEWID();

INSERT INTO Users (Id, FullName, Email, IsActive) VALUES 
(@UserId1, 'Иван Иванов', 'ivan@test.com', 1),
(@UserId2, 'Анна Смирнова', 'anna@test.com', 1);

INSERT INTO ProjectMembers (ProjectId, UserId, RoleName) VALUES 
(1, @UserId1, 'Менеджер'),
(2, @UserId2, 'Разработчик');

INSERT INTO Tasks (Title, ProjectId, StatusId, AssigneeId, EstimatedHours) VALUES 
('Нарисовать логотип', 1, 2, @UserId1, 10.5),
('Сделать таблицы', 2, 1, @UserId2, 8.0),
('Мелкая правка', 1, 4, NULL, 6.0);

INSERT INTO Comments (TaskId, AuthorId, Text, CreatedAt) VALUES 
(1, @UserId1, 'Я нашел ошибку в цветах', GETDATE()),
(2, @UserId2, 'Всё работает', GETDATE());
