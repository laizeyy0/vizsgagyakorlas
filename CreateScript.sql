CREATE DATABASE IF NOT EXISTS webshopvizsga;
USE webshopvizsga;
CREATE TABLE Categories(
    CategoryId INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName varchar(100) NOT NULL UNIQUE
);
CREATE TABLE Products(
    ProductId INT AUTO_INCREMENT PRIMARY KEY,
	ProductCode VARCHAR(20) NOT NULL UNIQUE,
	ProductName VARCHAR(150) NOT NULL,
	CategoryId INT NOT NULL,
	Unit VARCHAR(20) NOT NULL,
	ListPrice DECIMAL(12,2) NOT NULL CHECK (ListPrice >= 0),
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
CREATE TABLE Customers(
    CustomerId INT AUTO_INCREMENT PRIMARY KEY,
    Email varchar(150) NOT NULL UNIQUE,
    CustomerName varchar(150) NOT NULL,
    City varchar(100) NOT NULL
);
CREATE TABLE Orders(
    OrderId INT AUTO_INCREMENT PRIMARY KEY,
    OrderNumber VARCHAR(20) NOT NULL UNIQUE,
	OrderDate DATE NOT NULL,
	CustomerId INT NOT NULL,
	`Status` VARCHAR(20) NOT NULL CHECK(`Status` IN('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')),
	FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);
CREATE TABLE OrderItems(
    OrderId INT,
	ProductId INT,
	Quantity INT NOT NULL CHECK (Quantity > 0),
	UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),
    PRIMARY KEY (OrderId, ProductId),
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);