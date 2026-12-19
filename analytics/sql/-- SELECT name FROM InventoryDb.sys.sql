-- SELECT name FROM InventoryDb.sys.tables ORDER BY name;
-- SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
-- FROM InventoryDb.INFORMATION_SCHEMA.COLUMNS
-- WHERE TABLE_NAME = 'Products';
-- SELECT c.Name, COUNT(*) AS Products
-- FROM InventoryDb.dbo.Products p
-- JOIN InventoryDb.dbo.Categories c ON c.Id = p.CategoryId
-- GROUP BY c.Name
-- ORDER BY c.Name;
-- 
SELECT COUNT(*) AS Mismatches
FROM InventoryDb.dbo.StockLevels sl
LEFT JOIN (
    SELECT ProductId, LocationId, SUM(QuantityChange) AS Qty
    FROM InventoryDb.dbo.StockMovements
    GROUP BY ProductId, LocationId
) m ON m.ProductId = sl.ProductId AND m.LocationId = sl.LocationId
WHERE sl.QuantityOnHand <> ISNULL(m.Qty, 0);
