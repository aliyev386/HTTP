CREATE DATABASE Restorant;
GO
Use Restorant

CREATE TABLE Foods
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(255) NULL
);
GO

INSERT INTO Foods (Name, Category, Price, Description) VALUES
('Pizza Margherita', 'Main', 12.50, 'Classic Italian pizza with cheese and tomato'),
('Cheeseburger', 'Main', 10.00, 'Juicy beef patty with cheddar cheese'),
('Caesar Salad', 'Salad', 8.00, 'Romaine lettuce with Caesar dressing'),
('Chocolate Cake', 'Dessert', 6.50, 'Rich chocolate layered cake'),
('Espresso', 'Drink', 3.00, 'Strong Italian coffee shot');
GO

SELECT * FROM Foods;
GO





