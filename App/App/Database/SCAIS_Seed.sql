

DECLARE @pwd VARCHAR(255) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Password123'), 2);

INSERT INTO users_type (ID, type_name) VALUES (1, 'admin'), (2, 'adviser'), (3, 'student');

DECLARE @dept UNIQUEIDENTIFIER = NEWID();
INSERT INTO departments (ID, name) VALUES (@dept, 'Department of IT');

DECLARE @spProg UNIQUEIDENTIFIER = NEWID(), @spNet UNIQUEIDENTIFIER = NEWID(),
        @spCyber UNIQUEIDENTIFIER = NEWID(), @spDb UNIQUEIDENTIFIER = NEWID();
INSERT INTO specializations (ID, name) VALUES
	(@spProg, 'Programming'), (@spNet, 'Networking'), (@spCyber, 'Cybersecurity'), (@spDb, 'Database');

DECLARE @uSara UNIQUEIDENTIFIER = NEWID(), @uHassan UNIQUEIDENTIFIER = NEWID(), @uNoor UNIQUEIDENTIFIER = NEWID(),
        @uFatima UNIQUEIDENTIFIER = NEWID(), @uAli UNIQUEIDENTIFIER = NEWID(),
        @uZainab UNIQUEIDENTIFIER = NEWID(), @uMaryam UNIQUEIDENTIFIER = NEWID();

INSERT INTO users (ID, first_name, last_name, email, phone, DOB, password, user_type_id) VALUES
	(@uSara,   'Sara',    'Jaffar', 'sara.jaffar@bit.edu.bh',  '+97333000001', '1990-05-12', @pwd, 1),
	(@uHassan, 'Hassan',  'Ali',    'hassan.ali@bit.edu.bh',   '+97333000002', '1982-02-20', @pwd, 2),
	(@uNoor,   'Noor',    'Saleh',  'noor.saleh@bit.edu.bh',   '+97333000003', '1986-11-03', @pwd, 2),
	(@uFatima, 'Fatima',  'Ahmed',  'fatima.ahmed@bit.edu.bh', '+97333000004', '2004-08-15', @pwd, 3),
	(@uAli,    'Ali',     'Hasan',  'ali.hasan@bit.edu.bh',    '+97333000005', '2004-01-27', @pwd, 3),
	(@uZainab, 'Zainab',  'Mahdi',  'zainab.mahdi@bit.edu.bh', '+97333000006', '2005-06-09', @pwd, 3),
	(@uMaryam, 'Maryam',  'Isa',    'maryam.isa@bit.edu.bh',   '+97333000007', '2005-03-04', @pwd, 3);

INSERT INTO addresses (user_id, country, city, street) VALUES
	(@uFatima, 'Bahrain', 'Manama', 'Road 1234, Block 316'),
	(@uHassan, 'Bahrain', 'Isa Town', 'Road 22, Block 806');

INSERT INTO advisers (ID, user_id, department_id) VALUES
	('202001001', @uHassan, @dept),
	('202101002', @uNoor,   @dept);

INSERT INTO students (ID, user_id, specializations_id, adviser_id) VALUES
	('202301234', @uFatima, @spDb,    '202001001'),
	('202301118', @uAli,    @spProg,  '202001001'),
	('202302045', @uZainab, @spCyber, '202001001'),
	('202302210', @uMaryam, @spDb,    NULL);

INSERT INTO courses (code, name, specialization) VALUES
	('IT5001', 'Computer Systems',                       NULL),
	('MA5002', 'Math for Computing',                     NULL),
	('IT5003', 'Unix Systems',                           NULL),
	('IT5004', 'Programming 1',                          NULL),
	('IT6001', 'Programming 2',                          NULL),
	('IT6005', 'Web Technologies',                       NULL),
	('IT6021', 'Advanced Networking',                    NULL),
	('IT6030', 'Systems Analysis',                       NULL),
	('IT7090', 'Capstone Project',                       NULL),
	('IT6002', 'Database 1',                             @spDb),
	('IT7002', 'Database 2',                             @spDb),
	('IT7003', 'Data Warehousing',                       @spDb),
	('IT7041', 'Database Administration',                @spDb),
	('IT6010', 'Object Oriented Design',                 @spProg),
	('IT7021', 'Networking and Data Communications 2',   @spNet),
	('IT7022', 'Wireless Communication',                 @spNet),
	('IT7031', 'Defense in Depth',                       @spCyber);

INSERT INTO course_prerequisite (course_id, prereq_course_id, type)
SELECT c.ID, r.ID, v.type
FROM (VALUES
	('IT6001', 'IT5004', 'PRE'),
	('IT6002', 'IT5004', 'PRE'),
	('IT6005', 'IT5004', 'PRE'),
	('IT6021', 'IT5001', 'PRE'),
	('IT6030', 'IT6001', 'PRE'),
	('IT6010', 'IT6001', 'PRE'),
	('IT7002', 'IT6002', 'PRE'),
	('IT7003', 'IT6002', 'PRE'),
	('IT7003', 'IT7002', 'CO'),
	('IT7041', 'IT7002', 'PRE'),
	('IT7021', 'IT6021', 'PRE'),
	('IT7022', 'IT6021', 'PRE'),
	('IT7031', 'IT6021', 'PRE'),
	('IT7090', 'IT6030', 'PRE')
) v(course, required, type)
JOIN courses c ON c.code = v.course
JOIN courses r ON r.code = v.required;

INSERT INTO semesters (year, semester_number, start_date, end_date) VALUES
	(2024, 2, '2024-09-15', '2025-01-15'),   
	(2025, 1, '2025-01-26', '2025-05-30'),   
	(2025, 2, '2025-09-14', '2026-01-14'),   
	(2026, 1, '2026-01-25', '2026-05-29'),  
	(2026, 2, '2026-09-13', '2027-01-13'),  
	(2027, 1, '2027-01-24', '2027-05-30');   

INSERT INTO course_offerings (course_id, semester_id)
SELECT c.ID, s.ID
FROM courses c CROSS JOIN semesters s
WHERE s.year = 2027 AND s.semester_number = 1
  AND c.code IN ('IT7002', 'IT6005', 'IT7003', 'IT7041', 'IT7021', 'IT6010', 'IT6030');

INSERT INTO enrollments (course_id, student_id, semester_id, grade, status)
SELECT c.ID, v.student, s.ID, v.grade, v.status
FROM (VALUES
	('IT5001', '202301234', 2024, 2, 'A',  'completed'),
	('MA5002', '202301234', 2024, 2, 'B+', 'completed'),
	('IT5003', '202301234', 2025, 1, 'A-', 'completed'),
	('IT5004', '202301234', 2025, 1, 'B',  'completed'),
	('IT6005', '202301234', 2025, 2, 'F',  'failed'),
	('IT6002', '202301234', 2025, 2, 'A',  'completed'),
	('IT6001', '202301234', 2026, 2, NULL, 'in-progress'),
	('IT6021', '202301234', 2026, 2, NULL, 'in-progress'),
	('IT6030', '202301234', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202301118', 2024, 2, 'B',  'completed'),
	('IT5004', '202301118', 2024, 2, 'A',  'completed'),
	('IT6001', '202301118', 2025, 1, 'A-', 'completed'),
	('IT6010', '202301118', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202302045', 2025, 2, 'B+', 'completed'),
	('IT6021', '202302045', 2026, 2, NULL, 'in-progress')
) v(code, student, yr, num, grade, status)
JOIN courses c ON c.code = v.code
JOIN semesters s ON s.year = v.yr AND s.semester_number = v.num;

DECLARE @plan UNIQUEIDENTIFIER = NEWID();
INSERT INTO course_plan (ID, semester_id, student_id, status)
SELECT @plan, s.ID, '202301234', NULL
FROM semesters s WHERE s.year = 2027 AND s.semester_number = 1;

INSERT INTO course_plan_items (plan_id, course_id)
SELECT @plan, c.ID FROM courses c WHERE c.code IN ('IT7002', 'IT7003', 'IT6005');

SELECT 'users' AS [table], COUNT(*) AS [rows] FROM users
UNION ALL SELECT 'courses', COUNT(*) FROM courses
UNION ALL SELECT 'enrollments', COUNT(*) FROM enrollments
UNION ALL SELECT 'course_offerings', COUNT(*) FROM course_offerings;
