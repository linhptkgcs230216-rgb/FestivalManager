-- SQL Server sample data. Safe to run more than once; email and link rows are checked first.
USE festival_ops;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'hoangmy@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role,fee)
    VALUES (N'Hoang My',N'+84 90 000 0001',N'hoangmy@gre.ac.uk',N'Performer',1800.00);
IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'nguyenminh@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role,fee)
    VALUES (N'Nguyen Minh',N'+84 90 000 0002',N'nguyenminh@gre.ac.uk',N'Performer',1200.00);
IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'chivinh@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role,hourly_rate,employment_type,weekly_hours)
    VALUES (N'Chi Vinh',N'+84 90 000 0003',N'chivinh@gre.ac.uk',N'Crew',16.50,N'FullTime',35);
IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'anhkhoi@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role,hourly_rate,employment_type,weekly_hours)
    VALUES (N'Anh Khoi',N'+84 90 000 0004',N'anhkhoi@gre.ac.uk',N'Crew',14.00,N'PartTime',18);
IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'tuyetnhi@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role)
    VALUES (N'Tuyet Nhi',N'+84 90 000 0005',N'tuyetnhi@gre.ac.uk',N'Vendor');
IF NOT EXISTS (SELECT 1 FROM dbo.people WHERE email=N'kimngan@gre.ac.uk')
    INSERT INTO dbo.people (name,telephone,email,role)
    VALUES (N'Kim Ngan',N'+84 90 000 0006',N'kimngan@gre.ac.uk',N'Vendor');
GO

INSERT INTO dbo.performer_genres (person_id,genre)
SELECT p.person_id, v.genre
FROM (VALUES (N'hoangmy@gre.ac.uk',N'Indie'),(N'hoangmy@gre.ac.uk',N'Pop'),
             (N'nguyenminh@gre.ac.uk',N'House'),(N'nguyenminh@gre.ac.uk',N'Electronic')) AS v(email,genre)
JOIN dbo.people AS p ON p.email=v.email
WHERE NOT EXISTS (SELECT 1 FROM dbo.performer_genres AS g WHERE g.person_id=p.person_id AND g.genre=v.genre);

INSERT INTO dbo.vendor_categories (person_id,category)
SELECT p.person_id, v.category
FROM (VALUES (N'tuyetnhi@gre.ac.uk',N'Food'),(N'tuyetnhi@gre.ac.uk',N'Drinks'),(N'tuyetnhi@gre.ac.uk',N'Desserts'),
             (N'kimngan@gre.ac.uk',N'Clothing'),(N'kimngan@gre.ac.uk',N'Posters'),(N'kimngan@gre.ac.uk',N'Accessories')) AS v(email,category)
JOIN dbo.people AS p ON p.email=v.email
WHERE NOT EXISTS (SELECT 1 FROM dbo.vendor_categories AS c WHERE c.person_id=p.person_id AND c.category=v.category);
GO
