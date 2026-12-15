/* ============================================================
   Asset-wise expense tracking
   Target database: ASSET_DB
   Each row = one expense against an asset, with an optional
   scanned bill image (stored on disk; path kept here) and the
   OCR-extracted party name / raw text.
   ============================================================ */
USE ASSET_DB;
GO

 
select * from dbo.AssetExpense