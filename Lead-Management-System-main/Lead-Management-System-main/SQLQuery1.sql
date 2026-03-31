INSERT INTO Leads (Name, Email, Phone, Company, Position, Status, Source, Priority, CreatedDate)
VALUES
('Rahul', 'rahul@gmail.com', '9876543210', 'TCS', 'Manager', 'New', 'Website', 'High', GETDATE()),

('Sneha', 'sneha@gmail.com', '9876543211', 'Infosys', 'HR', 'Contacted', 'Referral', 'Medium', GETDATE()),

('Amit', 'amit@gmail.com', '9876543212', 'Wipro', 'Developer', 'Qualified', 'Email', 'Low', GETDATE()),

('Priya', 'priya@gmail.com', '9876543213', 'HCL', 'Analyst', 'New', 'Website', 'High', GETDATE()),

('Karan', 'karan@gmail.com', '9876543214', 'Accenture', 'Manager', 'Converted', 'Call', 'High', GETDATE()),

('Meena', 'meena@gmail.com', '9876543215', 'IBM', 'Tester', 'Contacted', 'Social Media', 'Medium', GETDATE()),

('Rohit', 'rohit@gmail.com', '9876543216', 'Capgemini', 'Developer', 'New', 'Website', 'Low', GETDATE()),

('Neha', 'neha@gmail.com', '9876543217', 'Tech Mahindra', 'HR', 'Qualified', 'Email', 'High', GETDATE()),

('Arjun', 'arjun@gmail.com', '9876543218', 'L&T', 'Engineer', 'New', 'Referral', 'Medium', GETDATE()),

('Pooja', 'pooja@gmail.com', '9876543219', 'Cognizant', 'Manager', 'Contacted', 'Call', 'Low', GETDATE());

DELETE FROM Leads
WHERE LeadId NOT IN
(
    SELECT MIN(LeadId)
    FROM Leads
    GROUP BY Name
);
