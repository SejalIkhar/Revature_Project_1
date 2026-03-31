USE LeadDB;
GO
INSERT INTO dbo.Leads
(Name, Email, Phone, Company, Position, Status, Source, Priority, CreatedDate)
VALUES
('Riya', 'riya@gmail.com', '9876543210', 'TCS', 'HR', 'New', 'Website', 'High', GETDATE()),

('Simran', 'simran@gmail.com', '9876543211', 'Infosys', 'Manager', 'Contacted', 'LinkedIn', 'Medium', GETDATE()),

('Aman', 'aman@gmail.com', '9876543212', 'Wipro', 'Developer', 'Qualified', 'Referral', 'High', GETDATE()),

('Sneha', 'sneha@gmail.com', '9876543213', 'HCL', 'Tester', 'New', 'Website', 'Low', GETDATE()),

('Kunal', 'kunal@gmail.com', '9876543214', 'IBM', 'Analyst', 'Contacted', 'LinkedIn', 'Medium', GETDATE()),

('Megha', 'megha@gmail.com', '9876543215', 'Capgemini', 'Developer', 'Qualified', 'Referral', 'High', GETDATE()),

('Rohit', 'rohit@gmail.com', '9876543216', 'Tech Mahindra', 'HR', 'New', 'Website', 'Low', GETDATE()),

('Pooja', 'pooja@gmail.com', '9876543217', 'L&T', 'Engineer', 'Contacted', 'LinkedIn', 'Medium', GETDATE()),

('Arjun', 'arjun@gmail.com', '9876543218', 'Cognizant', 'Manager', 'Qualified', 'Referral', 'High', GETDATE()),

('Neha', 'neha@gmail.com', '9876543219', 'Accenture', 'Tester', 'New', 'Website', 'Low', GETDATE());
