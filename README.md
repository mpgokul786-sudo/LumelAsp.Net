

----- DB Creation ----
show databases;

create database salesDB;

use salesDB;

create table customer(
CustomerID varchar(100) primary key not null,
CustomerName varchar(100),
CustomerEmail varchar(100),
CustomerAddress text
);

create table Product(
ProductID varchar(255) primary key not null,
ProductName varchar(100),
Category varchar(255)
);

create table Orders(
OrderID varchar(100) primary key not null,
Region varchar(100),
DateofSale date,
QuantitySold int,
UnitPrice DECIMAL(4,2),
Discount DECIMAL(4,2),
ShippingCost DECIMAL(4,2),
PaymentMethod varchar(255),
CustomerID VARCHAR(100),
ProductID VARCHAR(100),
FOREIGN KEY (CustomerID) REFERENCES customer(CustomerID),
FOREIGN KEY (ProductID) REFERENCES Product(ProductID)
);

