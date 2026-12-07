create database GameStore
use GameStore
go

DROP TABLE IF EXISTS OrderDetails;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS KeyGame;
DROP TABLE IF EXISTS CategoryGame;
DROP TABLE IF EXISTS PlatformGame;
DROP TABLE IF EXISTS Games;
DROP TABLE IF EXISTS Platforms;
DROP TABLE IF EXISTS Categories;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Employees;
GO

create table Employees (
EmID varchar(50) primary key not null,
EmName nvarchar(100) not null,
Pass varchar(50) not null,
Phone varchar(10) not null,
Email varchar(100),
Salary decimal(18,2),
EmRole nvarchar(20) not null default 'Staff',
EmStatus nvarchar(20) not null default 'Active',
);
insert into Employees (EmID ,EmName, Pass, Phone, Email, Salary, EmRole, EmStatus) values
('EM00',N'Nguyễn Đức Anh', '000', '0987654321', 'ducanh@gmail.com', 10000000, 'Admin', 'Active'),
('EM01',N'Trần Ngọc Long', '123', '0123456789', 'longtran@gmail.com', 9000000, 'Staff', 'Active'),
('EM02',N'Nguyễn Thị Huyền Trang', '123', '0897654324', 'trangnguyen@gmail.com', 9000000, 'Staff', 'Active'),
('EM03',N'Trương Mỹ Hạnh', '123', '0123672892', 'hanhtruong@gmail.com', 9000000, 'Staff', 'Active'),
('EM04',N'Trịnh Xuân Dương', '123', '0127492749', 'duongtrinh@gmail.com', 9000000, 'Staff', 'Active');
select * from Employees

create table Customers (
CusID int identity(1,1) primary key not null,
CusName nvarchar(100) not null,
Phone varchar(10) not null,
Email varchar(100),
TotalOrders int default 0,
RewardPoints int default 0,
RankLevel nvarchar(20) default 'Bronze',
CreateAt datetime default getdate(),
);
insert into Customers(CusName, Phone, Email, TotalOrders, RewardPoints, RankLevel) 
values(N'Lê Minh Cường', '0988888888', 'cuong.le@gmail.com', 5, 50, 'Silver'),
(N'Đặng Hoàng Long', '0977777777', 'long.dh@gmail.com', 12, 150, 'Gold'),
(N'Nguyễn Mai Anh', '0966666666', 'maianh@gmail.com', 2, 10, 'Bronze'),
(N'Trần Tuấn Kiệt', '0955555555', 'kiet.tt@gmail.com', 0, 0, 'Bronze'),
(N'Bùi Phương Thảo', '0944444444', 'thao.bp@gmail.com', 25, 300, 'Platinum');
select * from Customers

create table Categories(
CateID int identity(1,1) primary key,
CateName nvarchar(100) not null,
);
insert into Categories values(N'Action (Hành động)'),
(N'RPG (Nhập vai)'),
(N'Strategy (Chiến thuật)'),
(N'Sports (Thể thao)'),
(N'Horror (Kinh dị)');
insert into Categories values(N'Puzzle (Giải đố)');
select * from Categories

create table Platforms(
PlatID int identity(1,1) primary key,
PlatName nvarchar(100) not null,
);
insert into Platforms values('PC (Steam)'),
('PlayStation 5'),
('Xbox Series X'),
('Nintendo Switch'),
('PC (Epic Games)');
select * from Platforms

create table Games(
GameID int identity(1,1) primary key,
GameName nvarchar(100) not null,
GameDescription nvarchar(max),
BasePrice decimal(18,2) not null,
DiscountPercent int default 0,
GameImage varchar(255),
ReleaseDate date,
Publisher nvarchar(100),
);
insert into Games (GameName, GameDescription, BasePrice, DiscountPercent, GameImage, ReleaseDate, Publisher)
values('Cyberpunk 2077', N'Game nhập vai thế giới mở tương lai', 990000.00, 10, 'null', '2020-12-10', 'CD Projekt Red'),
('Elden Ring', N'Game hành động nhập vai siêu khó', 1290000.00, 0, 'null', '2022-02-25', 'FromSoftware'),
('FC 25', N'Game bóng đá đỉnh cao', 1490000.00, 15, 'null', '2024-09-27', 'EA Sports'),
('Resident Evil 4 Remake', N'Game kinh dị sinh tồn kinh điển', 1060000.00, 20, 'null', '2023-03-24', 'Capcom'),
('Civilization VI', N'Game chiến thuật theo lượt xây dựng đế chế', 750000.00, 50, 'null', '2016-10-21', '2K Games');
select * from Games

create table CategoryGame(
GameID int not null,
CateID int not null,
primary key(GameID,CateID),
constraint FK_CategoryGame_Games foreign key(GameID) 
references Games(GameID) on delete cascade,
constraint FK_CategoryGame_Categories foreign key(CateID) 
references Categories(CateID) on delete cascade,
);
insert into CategoryGame(GameID, CateID)
values (1, 1),(1, 2),(2, 2),(3, 4),(4, 5);
select * from CategoryGame

create table PlatformGame(
PlatID int not null,
GameID int not null,
Status nvarchar(20) not null default 'Active',
primary key(PlatID,GameID),
constraint FK_PlatformGame_Platforms foreign key(PlatID) 
references Platforms(PlatID) on delete cascade,
constraint FK_PlatformGame_Games foreign key(GameID) 
references Games(GameID) on delete cascade,
);
insert into PlatformGame(PlatID, GameID, Status)
values(1, 1, 'Active'),(1, 2, 'Active'),(2, 2, 'Active'),(1, 3, 'Active'),(2, 4, 'Active'),(1, 5, 'Active');
select * from PlatformGame

create table KeyGame(
KeyID int identity(1,1) primary key,
KeyCode varchar(100) not null unique,
KeyStatus nvarchar(20) default 'Available',
GameID int not null,
PlatID int not null,
constraint FK_KeyGame_PlatformGame foreign key(PlatID, GameID) 
references PlatformGame(PlatID, GameID) on delete cascade,
);
insert into KeyGame (KeyCode, KeyStatus, GameID, PlatID) values
('CP2077-AAAA-BBBB-1111', 'Sold', 1, 1),
('CP2077-CCCC-DDDD-2222', 'Available', 1, 1),
('ELDEN-EEEE-FFFF-3333', 'Sold', 2, 1),
('FC25-GGGG-HHHH-4444', 'Available', 3, 1),
('RE4-IIII-JJJJ-5555', 'Available', 4, 2),
('ELDEN-PS55-KKKK-6666', 'Available', 2, 2);
select * from KeyGame

create table Orders(
OrderID int identity(1,1) primary key,
OrderDate datetime default getdate(),
TotalAmount decimal(18,2) not null,
PaymentStatus nvarchar(50) default 'Pending',
PaymentMethod nvarchar(50),
CusID int,
EmID varchar(50) not null,
Commission decimal(18,2) default 0,
constraint FK_Orders_Customers foreign key(CusID) 
references Customers(CusID),
constraint FK_Orders_Employees foreign key(EmID) 
references Employees(EmID),
);
insert into Orders (OrderDate, TotalAmount, PaymentStatus, PaymentMethod, CusID, EmID) values
('2026-09-15 09:30:00', 891000.00, 'Completed', N'Chuyển khoản', 1, 'EM00'),
('2026-09-16 14:15:00', 1290000.00, 'Completed', N'Tiền mặt', 2, 'EM03'),
('2026-09-20 10:00:00', 1266500.00, 'Completed', N'Ví MoMo', 3, 'EM02'),
('2026-09-22 16:45:00', 848000.00, 'Pending', N'Chuyển khoản', 1, 'EM04'),
('2026-09-25 11:20:00', 375000.00, 'Completed', N'Tiền mặt', 5, 'EM03');
select * from Orders
update Orders set PaymentMethod = N'Bank Transfer' where OrderID = 1
update Orders set PaymentMethod = N'Cash' where OrderID = 2
update Orders set PaymentMethod = N'Bank Transfer' where OrderID = 3
update Orders set PaymentMethod = N'Bank Transfer' where OrderID = 4
update Orders set PaymentMethod = N'Cash' where OrderID = 5
update Orders set PaymentMethod = N'Cash' where OrderID = 7

create table OrderDetails(
OrderDetailID int identity(1,1) primary key,
UnitPrice decimal(18,2) not null,
OrderID int not null,
GameID int not null,
KeyID int not null unique,
constraint FK_OrderDetails_Orders foreign key(OrderID) 
references Orders(OrderID) on delete cascade,
constraint FK_OrderDetails_Games foreign key(GameID) 
references Games(GameID),
constraint FK_OrderDetails_KeyGame foreign key(KeyID) 
references KeyGame(KeyID)
);
insert into OrderDetails values(891000.00, 1, 1, 1),
(1290000.00, 2, 2, 3), 
(1266500.00, 3, 3, 4),
(848000.00, 4, 4, 5),
(375000.00, 5, 5, 2);
select * from OrderDetails

select od.OrderDetailID, o.OrderID, g.GameName, od.UnitPrice, k.KeyCode
from OrderDetails od
join Orders o on od.OrderID = o.OrderID
join Games g on od.GameID = g.GameID
join KeyGame k on od.KeyID = k.KeyID

select o.OrderID, o.OrderDate, c.CusName, c.Phone, e.EmName,
o.TotalAmount, o.PaymentStatus
from Orders o
join Customers c on o.CusID = c.CusID
join Employees e on o.EmID = e.EmID

select g.GameID, g.GameName, c.CateName, g.BasePrice
from Games g
join CategoryGame cg on g.GameID = cg.GameID
join Categories c on cg.CateID = c.CateID

select g.GameID, g.GameName, k.KeyCode, k.KeyStatus
from Games g
join KeyGame k on g.GameID = k.GameID
where k.KeyStatus = 'Available'

select e.EmName, e.EmRole, COUNT(o.OrderID) as Total_Order, 
SUM(o.TotalAmount)
from Employees e
join Orders o on o.EmID = e.EmID
group by e.EmID,e.EmName, e.EmRole

select MAX(BasePrice) as Max_Price, MIN(BasePrice) as Min_Price
from Games

update Games
set DiscountPercent = 15
where GameID = 1
select * from Games

delete from Categories
where CateID = 6
select * from Categories

select o.OrderID, o.EmID, o.CusID, od.GameID, 
od.KeyID, od.UnitPrice, o.TotalAmount
from Orders o
join OrderDetails od on o.OrderID = od.OrderID

select o.OrderID, o.OrderDate, e.EmName, 
g.GameName, k.KeyCode, od.UnitPrice as TotalAmount
from Orders o
join Employees e on e.EmID = o.EmID
join OrderDetails od on od.OrderID = o.OrderID
join Games g on g.GameID = od.GameID
join KeyGame k on k.KeyID = od.KeyID

SELECT o.OrderID, o.OrderDate, c.CusName, c.Phone, 
e.EmName, o.TotalAmount, o.PaymentStatus
FROM Orders o
JOIN Customers c ON o.CusID = c.CusID
JOIN Employees e ON o.EmID = e.EmID
WHERE c.Phone = '0988888888' 
  AND o.OrderDate BETWEEN '2026-09-01' AND '2026-09-30';

SELECT * FROM Games 
WHERE BasePrice BETWEEN 500000 AND 1500000 
ORDER BY BasePrice ASC;