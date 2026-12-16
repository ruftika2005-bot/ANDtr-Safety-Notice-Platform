USE ANDtrSafetyNoticeDb;

SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @ReviewID INT;
DECLARE @ReviewNoticeID INT;
DECLARE @SharedFindingID INT;

-- 1. Create a sample employee review
INSERT INTO dbo.Reviews
(
    Title,
    Description,
    Status,
    Created_At,
    Updated_At,
    Employee_ID
)
VALUES
(
    'Defibrillator Safety Review - Test',
    'Review of defibrillator battery safety risks.',
    'Saved',
    GETUTCDATE(),
    GETUTCDATE(),
    2
);

SET @ReviewID = SCOPE_IDENTITY();


-- 2. Add a notice to the review
INSERT INTO dbo.ReviewNotices
(
    Review_ID,
    Notice_ID,
    Employee_Note,
    Added_At,
    Priority,
    Group_ID,
    Display_Order,
    Is_Shared,
    Analysis_Finding
)
VALUES
(
    @ReviewID,
    3,
    'Battery performance should be checked regularly.',
    GETUTCDATE(),
    'High',
    NULL,
    1,
    1,
    'The battery issue may affect device reliability.'
);

SET @ReviewNoticeID = SCOPE_IDENTITY();


-- 3. Share the finding with the demo customer
INSERT INTO dbo.SharedFindings
(
    Review_ID,
    Customer_ID,
    Shared_By_User_ID,
    Shared_At,
    Finding_Title,
    Analysis_Finding
)
VALUES
(
    @ReviewID,
    1,
    2,
    GETUTCDATE(),
    'Defibrillator Battery Safety Finding - Test',
    'The employee identified a potential battery failure risk.'
);

SET @SharedFindingID = SCOPE_IDENTITY();


-- 4. Connect the shared finding to the notice
INSERT INTO dbo.SharedNotices
(
    Shared_Finding_ID,
    Review_Notice_ID
)
VALUES
(
    @SharedFindingID,
    @ReviewNoticeID
);

COMMIT TRANSACTION;

-- Display inserted records
SELECT * FROM dbo.Reviews;
SELECT * FROM dbo.ReviewNotices;
SELECT * FROM dbo.SharedFindings;
SELECT * FROM dbo.SharedNotices;