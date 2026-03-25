USE EducationDB;
GO
-- Выборка данных с фильтрацией и сортировкой
SELECT 
    Title, 
    EstimatedHours
FROM 
    Tasks
WHERE 
    EstimatedHours > 5.0 
    AND StatusId != 4 
ORDER BY 
    EstimatedHours DESC;

-- Удаление, изменение данных
UPDATE 
    Projects
SET 
    Budget = Budget * 1.10
WHERE 
    Name = 'Редизайн сайта';

DELETE FROM 
    Comments 
WHERE 
    Text LIKE '%ошибку%';

-- Выборка с группировкой
SELECT 
    ProjectId, 
    COUNT(Id) AS TotalTasks,
    SUM(EstimatedHours) AS TotalHours
FROM 
    Tasks
GROUP BY 
    ProjectId;

-- Выборка из нескольких связанных таблиц
-- Пересечение (INNER JOIN)
SELECT 
    t.Title AS TaskName, 
    s.Name AS StatusName, 
    u.FullName AS Assignee
FROM 
    Tasks t
INNER JOIN 
    TaskStatuses s ON t.StatusId = s.Id
INNER JOIN 
    Users u ON t.AssigneeId = u.Id;
-- Левое соединение (LEFT JOIN)
SELECT 
    u.FullName, 
    u.Email,
    t.Title AS TaskTitle
FROM 
    Users u
LEFT JOIN 
    Tasks t ON u.Id = t.AssigneeId;
-- Правое соединение (RIGHT JOIN)
SELECT 
    p.Name AS ProjectName, 
    pm.RoleName
FROM 
    ProjectMembers pm
RIGHT JOIN 
    Projects p ON pm.ProjectId = p.Id;