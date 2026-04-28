SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE COLUMN_NAME = 'Id' 
AND TABLE_NAME IN ('Users', 'Products', 'Orders', 'OrderDetails', 'Categories', 'ProductImages', 'Roles');