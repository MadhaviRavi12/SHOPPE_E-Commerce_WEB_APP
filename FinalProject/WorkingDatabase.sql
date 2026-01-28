create database ShoppeDB


CREATE TABLE Accounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Mobile NVARCHAR(15) NULL,
    Address NVARCHAR(500) NULL,
    RoleType TINYINT NOT NULL, -- 1=Admin, 2=Retailer, 3=User
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LastPasswordChangedDate DATETIME2 NULL
);



CREATE TABLE Customers (
    CustomerId INT IDENTITY(1000,1) PRIMARY KEY,
    AccountId INT NOT NULL UNIQUE,
    CustomerName NVARCHAR(150) NOT NULL,

    CONSTRAINT FK_Customers_Accounts
        FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);

CREATE TABLE Retailers (
    RetailerId INT IDENTITY(100,1) PRIMARY KEY,
    AccountId INT NOT NULL UNIQUE,
    RetailerName NVARCHAR(150) NOT NULL,
    BusinessName NVARCHAR(200) NOT NULL,
    IsApproved BIT NOT NULL DEFAULT 0,
    ApprovedDate DATETIME2 NULL,

    CONSTRAINT FK_Retailers_Accounts
        FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);


CREATE TABLE Admins (
    AdminId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL UNIQUE,
    AdminName NVARCHAR(150) NOT NULL,

    CONSTRAINT FK_Admins_Accounts
        FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);


CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(150) NOT NULL UNIQUE
);


CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL,
    CategoryId INT NOT NULL,
    RetailerId INT NOT NULL,
    ImageUrl NVARCHAR(500) NULL,
    IsApproved BIT NOT NULL DEFAULT 0,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsOutOfStock AS (
        CASE 
            WHEN Quantity <= 0 THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END
    ),

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),

    CONSTRAINT FK_Products_Retailers
        FOREIGN KEY (RetailerId) REFERENCES Retailers(RetailerId)
);


CREATE TABLE Wishlist (
    WishlistId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    ProductId INT NOT NULL,

    CONSTRAINT FK_Wishlist_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),

    CONSTRAINT FK_Wishlist_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId),

    CONSTRAINT UQ_Wishlist UNIQUE (CustomerId, ProductId)
);


CREATE TABLE Cart (
    CartId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),

    CONSTRAINT FK_Cart_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),

    CONSTRAINT FK_Cart_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId),

    CONSTRAINT UQ_Cart UNIQUE (CustomerId, ProductId)
);


CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    OrderDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    OrderStatus NVARCHAR(50) NOT NULL,

    CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);


CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_OrderDetails_Orders
        FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),

    CONSTRAINT FK_OrderDetails_Products
        FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);


CREATE TABLE OrderTracking (
    TrackingId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    OrderStatus NVARCHAR(50) NOT NULL,
    StatusDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Remarks NVARCHAR(300) NULL,

    CONSTRAINT FK_OrderTracking_Orders
        FOREIGN KEY (OrderId) REFERENCES Orders(OrderId)
);



-- Altered password table 


CREATE TABLE PasswordResetTokens (
    TokenId INT IDENTITY(1,1) PRIMARY KEY, 
    AccountId INT NOT NULL, 
    ResetToken UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    ExpiryDate DATETIME2 NOT NULL,         
    IsUsed BIT NOT NULL DEFAULT 0,         
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
 
    CONSTRAINT FK_PasswordResetTokens_Accounts
        FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId),
 
    -- Ensure each token is unique
    CONSTRAINT UQ_PasswordResetTokens_ResetToken UNIQUE (ResetToken)
);


--- altered compare table

CREATE TABLE CompareProducts (
 
CompareId INT IDENTITY PRIMARY KEY, 
CustomerId INT NOT NULL, 
ProductId INT NOT NULL, 
AddedDate DATETIME2 DEFAULT GETUTCDATE(),

CONSTRAINT FK_Compare_User FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerID), 
CONSTRAINT FK_Compare_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId), 
CONSTRAINT UQ_User_Product UNIQUE (CustomerId, ProductId) 
);

----------------------------------------------------------------------------------------


INSERT INTO Accounts (Email, PasswordHash, Mobile, Address, RoleType)
VALUES 
('admin@gmail.com', 'hash_admin123', '9876543210', 'Admin Street, Hyderabad', 1),
('retailer1@gmail.com', 'hash_retailer1', '9123456780', 'Retailer Lane, Hyderabad', 2),
('retailer2@gmail.com', 'hash_retailer2', '9988776655', 'Retailer Lane, Chennai', 2),
('user1@gmail.com', 'hash_user1', '9000123456', 'User Street, Hyderabad', 3),
('user2@gmail.com', 'hash_user2', '9012345678', 'User Street, Bangalore', 3);


INSERT INTO Customers (AccountId, CustomerName)
VALUES 
(4, 'Nagamani'),
(5, 'Dharani');


INSERT INTO Retailers (AccountId, RetailerName, BusinessName, IsApproved, ApprovedDate)
VALUES 
(2, 'Manikanta Retail', 'Manikanta Traders', 1, GETUTCDATE()),
(3, 'Madhavi Stores', 'Madhavi Enterprises', 1, GETUTCDATE());


INSERT INTO Admins (AccountId, AdminName)
VALUES (1, 'Logesh');

INSERT INTO Categories (CategoryName)
VALUES ('Electronics'), ('Clothing'), ('Books');

INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES 
('Smartphone', 'Android 12', 50000, 10, 1, 100, 'smartphone.jpg', 1),
('T-Shirt', 'Cotton White', 500, 50, 2, 100, 'tshirt.jpg', 1),
('Laptop', 'Core i7, 16GB RAM', 75000, 5, 1, 101, 'laptop.jpg', 1),
('Book', 'SQL for Beginners', 300, 20, 3, 101, 'sql_book.jpg', 1);

INSERT INTO Wishlist (CustomerId, ProductId)
VALUES 
(1000, 1),
(1000, 4),
(1001, 2);


INSERT INTO Cart (CustomerId, ProductId, Quantity)
VALUES 
(1000, 2, 2),
(1001, 3, 1);


INSERT INTO Orders (CustomerId, TotalAmount, OrderStatus)
VALUES 
(1000, 1000, 'Pending'),
(1001, 75000, 'Completed');

INSERT INTO OrderDetails (OrderId, ProductId, Quantity, Price)
VALUES 
(1, 2, 2, 500),
(2, 3, 1, 75000);


INSERT INTO OrderTracking (OrderId, OrderStatus, Remarks)
VALUES 
(1, 'Pending', 'Order received'),
(2, 'Completed', 'Delivered successfully');


-- inserting sample data to password reset table

INSERT INTO PasswordResetTokens (AccountId, ExpiryDate)
VALUES 
    (1, DATEADD(MINUTE, 1, GETUTCDATE())),  
    (5, DATEADD(MINUTE, 2, GETUTCDATE()));  

select * from PasswordResetTokens



select * from Accounts
select * from Customers
select * from Products
select * from Categories
select * from Retailers
select * from Admins
select * from Orders
select * from OrderDetails
select * from OrderTracking
select * from Products
select * from CompareProducts
select * from Wishlist
select * from Cart
select * from Categories
select * from PasswordResetTokens



------------------------------------------------------------------------------------------

-- searching the products
Create PROCEDURE sp_Product_Search
(
    @SearchText NVARCHAR(200)
)
AS
BEGIN
    SET NOCOUNT ON;
 
    SELECT DISTINCT
        p.ProductId,
        p.ProductName,
        p.Description,
        p.Price,
        p.ImageUrl,
        p.IsOutOfStock,
        c.CategoryName,
        r.BusinessName AS RetailerName
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
    INNER JOIN Retailers r ON p.RetailerId = r.RetailerId
    WHERE 
        p.IsApproved = 1
        AND r.IsApproved = 1
        AND
        (
            p.ProductName LIKE '%' + @SearchText + '%'
            OR p.Description LIKE '%' + @SearchText + '%'
            OR c.CategoryName LIKE '%' + @SearchText + '%'
            OR r.BusinessName LIKE '%' + @SearchText + '%'
            OR CAST(p.Price AS NVARCHAR) LIKE '%' + @SearchText + '%'
        )
END;
 


-- get home page products

CREATE PROCEDURE sp_Product_GetHomePage
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.ProductId,
        p.ProductName,
        p.Price,
        p.ImageUrl,
        p.IsOutOfStock,
        c.CategoryName
    FROM Products p
    JOIN Categories c ON p.CategoryId = c.CategoryId
    JOIN Retailers r ON p.RetailerId = r.RetailerId
    WHERE p.IsApproved = 1
      AND r.IsApproved = 1
    ORDER BY p.CreatedDate DESC;
END;

--Get order by customers 
CREATE PROCEDURE sp_Order_GetByCustomer
(
    @CustomerId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        o.OrderId,
        o.OrderDate,
        o.TotalAmount,
        o.OrderStatus,
        od.ProductId,
        p.ProductName,
        od.Quantity,
        od.Price
    FROM Orders o
    JOIN OrderDetails od ON o.OrderId = od.OrderId
    JOIN Products p ON od.ProductId = p.ProductId
    WHERE o.CustomerId = @CustomerId
    ORDER BY o.OrderDate DESC;
END;

--Account Registrations All roles
CREATE PROCEDURE sp_Account_Register
(
    @Email NVARCHAR(255),
    @PasswordHash NVARCHAR(255),
    @Mobile NVARCHAR(15) = NULL,
    @Address NVARCHAR(500) = NULL,
    @RoleType TINYINT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Accounts WHERE Email = @Email)
    BEGIN
        RAISERROR ('Email already exists', 16, 1);
        RETURN;
    END

    INSERT INTO Accounts (Email, PasswordHash, Mobile, Address, RoleType)
    VALUES (@Email, @PasswordHash, @Mobile, @Address, @RoleType);

    SELECT SCOPE_IDENTITY() AS AccountId;
END;

--Add new product by the reatiler

CREATE PROCEDURE sp_Product_Add
(
    @ProductName NVARCHAR(200),
    @Description NVARCHAR(MAX),
    @Price DECIMAL(18,2),
    @Quantity INT,
    @CategoryId INT,
    @RetailerId INT,
    @ImageUrl NVARCHAR(500) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Retailers
        WHERE RetailerId = @RetailerId
          AND IsApproved = 1
    )
    BEGIN
        RAISERROR ('Retailer not approved', 16, 1);
        RETURN;
    END

    INSERT INTO Products
    (
        ProductName, Description, Price, Quantity,
        CategoryId, RetailerId, ImageUrl
    )
    VALUES
    (
        @ProductName, @Description, @Price, @Quantity,
        @CategoryId, @RetailerId, @ImageUrl
    );

    SELECT SCOPE_IDENTITY() AS ProductId;
END;


-- procedure to add products to compare page
CREATE PROCEDURE sp_AddToCompare
    @CustomerId INT,
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
 
    -- 1. Check if product already exists for customer
    IF EXISTS (
        SELECT 1 
        FROM CompareProducts 
        WHERE CustomerId = @CustomerId 
          AND ProductId = @ProductId
    )
    BEGIN
        RAISERROR ('Product already added for comparison.', 16, 1);
        RETURN;
    END
 
    -- 2. Check comparison limit (MAX 4)
    IF (
        SELECT COUNT(*) 
        FROM CompareProducts 
        WHERE CustomerId = @CustomerId
    ) >= 4
    BEGIN
        RAISERROR ('You can compare only up to 4 products.', 16, 1);
        RETURN;
    END
 
    -- 3. Insert product
    INSERT INTO CompareProducts (CustomerId, ProductId)
    VALUES (@CustomerId, @ProductId);
END;


-- procedure to remove products from compare page

CREATE PROCEDURE sp_RemoveFromCompare
    @CustomerId INT,
    @ProductId INT
AS
BEGIN
    DELETE FROM CompareProducts
    WHERE CustomerId = @CustomerId
      AND ProductId = @ProductId;
END;

-- procedure to fetch products from compare page

CREATE PROCEDURE sp_GetCompareProducts
    @CustomerId INT
AS
BEGIN
    SELECT 
        p.ProductId,
        p.ProductName,
        p.Price,
        p.ImageUrl
    FROM CompareProducts cp
    INNER JOIN Products p ON cp.ProductId = p.ProductId
    WHERE cp.CustomerId = @CustomerId
    ORDER BY cp.AddedDate;
END;

-- procedure to Login the account

CREATE PROCEDURE sp_Account_Login
(
    @Email NVARCHAR(255),
    @PasswordHash NVARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;
 
    SELECT 
        a.AccountId,
        a.Email,
        a.RoleType,
        r.IsApproved AS RetailerApproved
    FROM Accounts a
    LEFT JOIN Retailers r ON a.AccountId = r.AccountId
    WHERE a.Email = @Email
      AND a.PasswordHash = @PasswordHash;
END;
GO

---- stored procedure for password reset tokens and password change
 
CREATE PROCEDURE sp_PasswordReset_CreateToken
(
    @Email NVARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;
 
    DECLARE @AccountId INT;
 
    SELECT @AccountId = AccountId
    FROM Accounts
    WHERE Email = @Email;
 
    IF @AccountId IS NULL
    BEGIN
        RAISERROR('Account not found', 16, 1);
        RETURN;
    END
 
    INSERT INTO PasswordResetTokens
    (
        AccountId,
        ExpiryDate
    )
    VALUES
    (
        @AccountId,
        DATEADD(MINUTE, 10, GETUTCDATE()) -- OTP valid for 10 minutes
    );
 
    SELECT ResetToken
    FROM PasswordResetTokens
    WHERE TokenId = SCOPE_IDENTITY();
END;
 
------ verify token and reset password
 
CREATE PROCEDURE sp_PasswordReset_Confirm
(
    @ResetToken UNIQUEIDENTIFIER,
    @NewPasswordHash NVARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;
 
    DECLARE @AccountId INT;
 
    SELECT @AccountId = AccountId
    FROM PasswordResetTokens
    WHERE ResetToken = @ResetToken
      AND IsUsed = 0
      AND ExpiryDate >= GETUTCDATE();
 
    IF @AccountId IS NULL
    BEGIN
        RAISERROR('Invalid or expired token', 16, 1);
        RETURN;
    END
 
    UPDATE Accounts
    SET PasswordHash = @NewPasswordHash
    WHERE AccountId = @AccountId;
 
    UPDATE PasswordResetTokens
    SET IsUsed = 1
    WHERE ResetToken = @ResetToken;
END;


---------------------------------------------------------------------------------------------------------
-- adding new retailer accounts

INSERT INTO Accounts (Email, PasswordHash, Mobile, Address, RoleType)
VALUES 
('retailer3@gmail.com', 'hash_retailer3', '91234556790', 'Retailer Lane, Bangalore', 2),
('retailer4@gmail.com', 'hash_retailer4', '95739556790', 'Retailer Lane, Vizag', 2),
('retailer5@gmail.com', 'hash_retailer5', '97384556790', 'Retailer Lane, Udumalpet', 2)

-- adding new catagories

INSERT INTO Categories (CategoryName)
VALUES
('Home Appliances'),
('Sports & Fitness'),
('Stationery');

-- inserting new reatilers

INSERT INTO Retailers (AccountId, RetailerName, BusinessName, IsApproved, ApprovedDate)
VALUES 
(6, 'Nagamani Retail', 'Nagamani Traders', 1, GETUTCDATE()),
(7, 'Logesh Stores', 'Logesh Enterprises', 1, GETUTCDATE()),
(8, 'Dharani Mart', 'Dharani Traders', 1, GETUTCDATE());

select * from Retailers
select * from Products


-- to chech the retailers id

SELECT RetailerId
FROM Retailers;


-- inserting extra sample data for electronics category

INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Tablet', 'Android Tablet 10 inch', 25000, 15, 1, 100, 'https://m.media-amazon.com/images/I/61Q7-rMGN6L._AC_SL1500_.jpg', 1),
('Smartwatch', 'Fitness Smartwatch', 8000, 25, 1, 101, 'https://cdn.mos.cms.futurecdn.net/ZDDRrrbB6TTHFnhSDUFDtJ-1200-80.jpg', 1),
('Bluetooth Headphones', 'Noise Cancelling', 5000, 30, 1, 102, 'https://m.media-amazon.com/images/I/71F2ccIPPLL._AC_SL1500_.jpg', 1),
('Portable Speaker', 'Bluetooth Speaker', 3500, 20, 1, 103, 'https://m.media-amazon.com/images/I/81zT1JQ9a-L._AC_SL1500_.jpg', 1),
('Desktop PC', 'Intel i5, 8GB RAM', 60000, 5, 1, 104, 'https://pisces.bbystatic.com/image2/BestBuy_US/images/products/6511/6511875cv2d.jpg', 1),
('Gaming Console', 'Latest Model', 40000, 10, 1, 104, 'https://cdn.mos.cms.futurecdn.net/6h3XQrY49PGwpnEjr8EG4o-1920-80.jpg', 1),
('Digital Camera', 'DSLR 24MP', 45000, 7, 1, 100, 'https://sm.pcmag.com/t/pcmag_uk/review/c/canon-powe/canon-powershot-sx1-is_rydn.1200.jpg', 1),
('External Hard Drive', '1TB USB 3.0', 4500, 40, 1, 102, 'https://m.media-amazon.com/images/I/61v6altjw5L._AC_SL1500_.jpg', 1);

select * from Products


-- inserting extra sample datas for cloths category
INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Jeans', 'Blue Denim', 1200, 50, 2, 100, 'https://cdn.webshopapp.com/shops/298451/files/443938558/1600x2048x1/won-hundred-won-hundred-baggy-jeans-medium-base-bl.jpg', 1),
('Jacket', 'Leather Jacket', 3500, 15, 2, 101, 'https://tse2.mm.bing.net/th/id/OIP.qd1HxfHIZIqJZ7SBVaEuFwHaHa?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Shirt', 'Formal Shirt', 1500, 30, 2, 102, 'https://tse4.mm.bing.net/th/id/OIP.6S8mXcdihELnr8Wn3RppYwHaJQ?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Sweater', 'Woolen Sweater', 2000, 25, 2, 101, 'https://tse4.mm.bing.net/th/id/OIP.4yUVWH0SgEhO27_zoHVlEwHaEw?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Cap', 'Baseball Cap', 500, 60, 2, 102, 'https://image.made-in-china.com/2f0j00giNlYjdKGFBo/Custom-Men-5-Panel-Cap-Embroidery-Logo-Perforated-Laser-Cutting-Hole-Drilled-Baseball-Hat-Waterproof-Sports-Cap.jpg', 1),
('Socks', 'Cotton Socks', 200, 100, 2, 103, 'https://tse3.mm.bing.net/th/id/OIP.2kDQeb6wLhlEAMKRJUoQDQHaHa?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Kurta', 'Traditional Wear', 1800, 20, 2, 104, 'https://tse3.mm.bing.net/th/id/OIP.tVtXo33Cahik1_XkxOt4pAHaLG?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Trousers', 'Formal Trousers', 1700, 15, 2, 103, 'https://img3.junaroad.com/uiproducts/19995922/zoom_0-1687258897.jpg', 1),
('Skirt', 'Pleated Skirt', 1500, 10, 2, 104, 'https://tse3.mm.bing.net/th/id/OIP.FcQ29nVQyheFLB6nGNfPYwHaLH?rs=1&pid=ImgDetMain&o=7&rm=3', 1);

-- inserting extra sample datas for Books category


INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Java Programming', 'Beginner to Advanced', 400, 20, 3, 100, 'https://m.media-amazon.com/images/I/81lzazdugUL._SL1500_.jpg', 1),
('Python Cookbook', 'Python Recipes', 450, 25, 3, 101, 'https://m.media-amazon.com/images/I/91TnJtD9RfL.jpg', 1),
('C# Basics', 'Learning C#', 350, 15, 3, 102, 'https://tse1.mm.bing.net/th/id/OIP.RxQ-WaoJo_tfl6Um3CzjxQAAAA?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Database Design', 'ER Models and SQL', 500, 10, 3, 103, 'https://tse4.mm.bing.net/th/id/OIP.UngXyZULUK8DhRORZLhHYAAAAA?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Web Development', 'HTML, CSS, JS', 600, 12, 3, 104, 'https://m.media-amazon.com/images/I/61lMQR3OgyL._SL1331_.jpg', 1),
('Data Science', 'ML and AI Concepts', 700, 20, 3, 102, 'https://tse4.mm.bing.net/th/id/OIP.YsK-_ISgOTc1mjv_KmBb_gHaJ5?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Networking Basics', 'Computer Networks', 300, 30, 3, 100, 'https://m.media-amazon.com/images/I/71yCXihPnWL._SL1500_.jpg', 1),
('Operating Systems', 'OS Concepts', 550, 15, 3, 104, 'https://tse1.mm.bing.net/th/id/OIP.WEY81EdIeGWnODUi5CykBwHaIC?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Algorithms', 'Data Structures & Algorithms', 650, 10, 3, 103, 'https://m.media-amazon.com/images/I/71kBRLo8ZtL._SL1414_.jpg', 1);

-- inserting extra sample datas for Home Appliances category

INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Microwave Oven', '800W Microwave', 12000, 10, 4, 100, 'https://m.media-amazon.com/images/I/71HhkFPC8SL._AC_SL1500_.jpg', 1),
('Blender', 'Multi-purpose Blender', 4000, 15, 4, 102, 'https://tse4.mm.bing.net/th/id/OIP.nPIbQRSndDozK9UWzLjzNwHaHA?o=7rm=3&rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Refrigerator', 'Double Door', 35000, 5, 4, 103, 'https://5.imimg.com/data5/KY/BG/MY-28172552/haier-refrigerator.jpg', 1),
('Air Conditioner', '1.5 Ton Split AC', 40000, 7, 4, 101, 'https://5.imimg.com/data5/LY/CO/MY-28038415/kc-1-5-ton-split-ac-500x500.jpg', 1),
('Washing Machine', 'Top Load 7kg', 18000, 10, 4, 100, 'https://img.freepik.com/premium-photo/modern-washing-machine-isolated-white-background-close-up-front-view_402815-790.jpg', 1),
('Water Purifier', 'RO + UV', 12000, 12, 4, 101, 'https://m.media-amazon.com/images/I/61ObLMBQGiL._SL1500_.jpg', 1),
('Electric Kettle', '1.5L Kettle', 1200, 4, 4, 103, 'https://m.media-amazon.com/images/I/81Way6oKRRL._SL1500_.jpg', 1),
('Toaster', '2-Slice Toaster', 1500, 8, 4, 104, 'https://m.media-amazon.com/images/I/41PKWCJ2yKL.jpg', 1),
('Ceiling Fan', '1200mm Fan', 2500, 20, 4, 102, 'https://m.media-amazon.com/images/I/51xEBOdi8hL._SL1500_.jpg', 1),
('Room Heater', 'Electric Heater', 3000, 10, 4, 104, 'https://m.media-amazon.com/images/I/71VSVwFxkCL._AC_SL1500_.jpg', 1);

-- inserting extra sample datas for Sports & Fitness category

INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Yoga Mat', 'Non-slip Mat', 1200, 50, 5, 102, 'https://i5.walmartimages.com/asr/7194b717-6574-4f1b-9bc4-b78abda9fc5b_1.13371ceb48ae6d7c084827890f75235e.jpeg', 1),
('Dumbbell Set', '5kg-20kg', 4000, 20, 5, 103, 'https://tse4.mm.bing.net/th/id/OIP.XaMB66WX03VvOpMk7VILWAHaHa?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Treadmill', 'Motorized Treadmill', 25000, 5, 5, 102, 'https://tse4.mm.bing.net/th/id/OIP.mWIoDL_GACvKjLfUhRgYhgHaGn?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Jump Rope', 'Speed Rope', 500, 50, 5, 101, 'https://m.media-amazon.com/images/I/61hh8MLDiRL._AC_SL1400_.jpg', 1),
('Resistance Bands', 'Set of 5', 800, 30, 5, 102, 'https://pulsefitness.com/wp-content/uploads/2022/01/108B-AAA-1200.jpg', 1),
('Exercise Ball', 'Yoga Ball 65cm', 1500, 15, 5, 104, 'https://m.media-amazon.com/images/I/71ZKf0IRZIL._AC_SL1500_.jpg', 1),
('Pull-up Bar', 'Doorway Pull-up Bar', 2000, 10, 5, 103, 'https://m.media-amazon.com/images/I/51xEzSSyn3L._AC_SL1000_.jpg', 1),
('Running Shoes', 'Men Running Shoes', 3500, 20, 5, 102, 'https://m.media-amazon.com/images/I/81J3ZW2jNHL._UL1500_.jpg', 1),
('Fitness Tracker', 'Smart Fitness Band', 2500, 5, 5, 102, 'https://m.media-amazon.com/images/S/aplus-media-library-service-media/da5b7b00-83f8-4de7-9d27-78f7ab1ebc0f.__CR494,0,970,600_PT0_SX970_V1___.png', 1),
('Skipping Rope', 'PVC Rope', 500, 50, 5, 100, 'https://5.imimg.com/data5/SELLER/Default/2022/3/FV/BO/SQ/87115616/pvc-skipping-rope-500x500.JPG', 1);


-- inserting extra sample datas for Stationery category

INSERT INTO Products (ProductName, Description, Price, Quantity, CategoryId, RetailerId, ImageUrl, IsApproved)
VALUES
('Notebook', '200 Pages', 150, 100, 6, 102,'https://tse2.mm.bing.net/th/id/OIP._3BY8l3KifMpHC7_RHfvPQHaHa?rs=1&pid=ImgDetMain&o=7&rm=3', 1),
('Pen Set', 'Pack of 10', 250, 200, 6, 103, 'https://m.media-amazon.com/images/I/51cUTKgPsdL._SX679_.jpg', 1),
('Diary', 'Leather Diary', 500, 50, 6, 101, 'https://cdnjs.angroos.com/wp-content/uploads/2024/01/IMG_0455-scaled.jpg', 1),
('Stapler', 'Metal Stapler', 300, 150, 6, 104, 'https://m.media-amazon.com/images/I/71NONVWvgmL._AC_.jpg', 1),
('Pencil Box', 'Wooden Box', 200, 100, 6, 100, 'https://i.etsystatic.com/8057725/r/il/4a4a61/6394045719/il_800x800.6394045719_jf55.jpg', 1),
('Highlighter', 'Set of 5', 250, 120, 6, 103, 'https://m.media-amazon.com/images/I/71YbWzPc4BS._SL1500_.jpg', 1),
('Eraser', 'Pack of 10', 100, 200, 6, 102, 'https://m.media-amazon.com/images/I/71ZCdOgmjNL._AC_SL1500_.jpg', 1),
('Marker Pen', 'Permanent Marker', 300, 80, 6, 100, 'https://shop.addpens.com/wp-content/uploads/2023/05/02-PM-Blue-scaled.jpg', 1),
('Glue Stick', '50g Glue', 100, 150, 6, 104, 'https://eastman.co.uk/wp-content/uploads/2019/03/product_d_a_dags_2-700x700.jpg', 1),
('Scissors', 'Stainless Steel', 200, 75, 6, 100, 'https://www.duebuoiknives.it/files/9s48m5/forged_stainless_steel_duty_scissor.jpg', 1);

select * from Products