

-- SCAIS seed data: mock records for every table. Lookup tables (users_type, departments, specializations)
-- hold only the values the system needs; every other table has at least 15 rows.

-- All accounts share the password Password123, stored as a SHA-256 hash.
DECLARE @pwd VARCHAR(255) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Password123'), 2);

-- Lookup values.
INSERT INTO users_type (ID, type_name) VALUES (1, 'admin'), (2, 'adviser'), (3, 'student');

DECLARE @dept UNIQUEIDENTIFIER = NEWID();
INSERT INTO departments (ID, name) VALUES (@dept, 'Department of IT');

DECLARE @spProg UNIQUEIDENTIFIER = NEWID(), @spNet UNIQUEIDENTIFIER = NEWID(),
        @spCyber UNIQUEIDENTIFIER = NEWID(), @spDb UNIQUEIDENTIFIER = NEWID();
INSERT INTO specializations (ID, name) VALUES
	(@spProg, 'Programming'), (@spNet, 'Networking'), (@spCyber, 'Cybersecurity'), (@spDb, 'Database');

-- Users: 2 administrators, 15 advisers and 20 students. Every account uses the password Password123.
INSERT INTO users (first_name, last_name, email, phone, DOB, password, user_type_id) VALUES
	('Sara', 'Jaffar', 'sara.jaffar@bit.edu.bh', '+97333000001', '1990-05-12', @pwd, 1),
	('Hassan', 'Ali', 'hassan.ali@bit.edu.bh', '+97333000002', '1982-02-20', @pwd, 2),
	('Noor', 'Saleh', 'noor.saleh@bit.edu.bh', '+97333000003', '1986-11-03', @pwd, 2),
	('Fatima', 'Ahmed', 'fatima.ahmed@bit.edu.bh', '+97333000004', '2004-08-15', @pwd, 3),
	('Ali', 'Hasan', 'ali.hasan@bit.edu.bh', '+97333000005', '2004-01-27', @pwd, 3),
	('Zainab', 'Mahdi', 'zainab.mahdi@bit.edu.bh', '+97333000006', '2005-06-09', @pwd, 3),
	('Maryam', 'Isa', 'maryam.isa@bit.edu.bh', '+97333000007', '2005-03-04', @pwd, 3),
	('Ahmed', 'Mansoor', 'ahmed.mansoor@bit.edu.bh', '+97333000008', '1988-09-30', @pwd, 1),
	('Khalid', 'Yusuf', 'khalid.yusuf@bit.edu.bh', '+97333000009', '1975-01-10', @pwd, 2),
	('Layla', 'Hamad', 'layla.hamad@bit.edu.bh', '+97333000010', '1976-02-11', @pwd, 2),
	('Mahmood', 'Kadhem', 'mahmood.kadhem@bit.edu.bh', '+97333000011', '1977-03-12', @pwd, 2),
	('Huda', 'Rashid', 'huda.rashid@bit.edu.bh', '+97333000012', '1978-04-13', @pwd, 2),
	('Jassim', 'Nasser', 'jassim.nasser@bit.edu.bh', '+97333000013', '1979-05-14', @pwd, 2),
	('Amina', 'Taher', 'amina.taher@bit.edu.bh', '+97333000014', '1980-06-15', @pwd, 2),
	('Yousif', 'Salman', 'yousif.salman@bit.edu.bh', '+97333000015', '1981-07-16', @pwd, 2),
	('Reem', 'Abdulla', 'reem.abdulla@bit.edu.bh', '+97333000016', '1982-08-17', @pwd, 2),
	('Faisal', 'Mansoor', 'faisal.mansoor@bit.edu.bh', '+97333000017', '1983-09-18', @pwd, 2),
	('Dana', 'Ebrahim', 'dana.ebrahim@bit.edu.bh', '+97333000018', '1984-10-19', @pwd, 2),
	('Hamza', 'Jaber', 'hamza.jaber@bit.edu.bh', '+97333000019', '1985-11-20', @pwd, 2),
	('Nada', 'Sharif', 'nada.sharif@bit.edu.bh', '+97333000020', '1986-12-21', @pwd, 2),
	('Omar', 'Qassim', 'omar.qassim@bit.edu.bh', '+97333000021', '1975-01-22', @pwd, 2),
	('Hussain', 'Ali', 'hussain.ali@bit.edu.bh', '+97333000022', '2005-01-01', @pwd, 3),
	('Sayed', 'Jalal', 'sayed.jalal@bit.edu.bh', '+97333000023', '2006-06-08', @pwd, 3),
	('Eman', 'Habib', 'eman.habib@bit.edu.bh', '+97333000024', '2005-11-15', @pwd, 3),
	('Abbas', 'Mirza', 'abbas.mirza@bit.edu.bh', '+97333000025', '2005-04-22', @pwd, 3),
	('Mariam', 'Fardan', 'mariam.fardan@bit.edu.bh', '+97333000026', '2006-09-02', @pwd, 3),
	('Yaqoob', 'Isa', 'yaqoob.isa@bit.edu.bh', '+97333000027', '2005-02-09', @pwd, 3),
	('Kawther', 'Jawad', 'kawther.jawad@bit.edu.bh', '+97333000028', '2006-07-16', @pwd, 3),
	('Rashed', 'Bucheeri', 'rashed.bucheeri@bit.edu.bh', '+97333000029', '2006-12-23', @pwd, 3),
	('Ghadeer', 'Saeed', 'ghadeer.saeed@bit.edu.bh', '+97333000030', '2005-05-03', @pwd, 3),
	('Mohamed', 'Shehab', 'mohamed.shehab@bit.edu.bh', '+97333000031', '2006-10-10', @pwd, 3),
	('Sara', 'Matar', 'sara.matar@bit.edu.bh', '+97333000032', '2005-03-17', @pwd, 3),
	('Ahmed', 'Aradi', 'ahmed.aradi@bit.edu.bh', '+97333000033', '2007-08-24', @pwd, 3),
	('Fatema', 'Nooh', 'fatema.nooh@bit.edu.bh', '+97333000034', '2006-01-04', @pwd, 3),
	('Isa', 'Dhaif', 'isa.dhaif@bit.edu.bh', '+97333000035', '2005-06-11', @pwd, 3),
	('Zahra', 'Hilal', 'zahra.hilal@bit.edu.bh', '+97333000036', '2006-11-18', @pwd, 3),
	('Ali', 'Mahroos', 'ali.mahroos@bit.edu.bh', '+97333000037', '2005-04-25', @pwd, 3);

-- One home address for every user.
INSERT INTO addresses (user_id, country, city, street)
SELECT u.ID, 'Bahrain', v.city, v.street
FROM (VALUES
	('sara.jaffar@bit.edu.bh', 'Manama', 'Road 100, Block 300'),
	('hassan.ali@bit.edu.bh', 'Muharraq', 'Road 137, Block 311'),
	('noor.saleh@bit.edu.bh', 'Riffa', 'Road 174, Block 322'),
	('fatima.ahmed@bit.edu.bh', 'Isa Town', 'Road 211, Block 333'),
	('ali.hasan@bit.edu.bh', 'Hamad Town', 'Road 248, Block 344'),
	('zainab.mahdi@bit.edu.bh', 'Sitra', 'Road 285, Block 355'),
	('maryam.isa@bit.edu.bh', 'A''ali', 'Road 322, Block 366'),
	('ahmed.mansoor@bit.edu.bh', 'Budaiya', 'Road 359, Block 377'),
	('khalid.yusuf@bit.edu.bh', 'Jidhafs', 'Road 396, Block 388'),
	('layla.hamad@bit.edu.bh', 'Zallaq', 'Road 433, Block 399'),
	('mahmood.kadhem@bit.edu.bh', 'Sanabis', 'Road 470, Block 410'),
	('huda.rashid@bit.edu.bh', 'Tubli', 'Road 507, Block 421'),
	('jassim.nasser@bit.edu.bh', 'Manama', 'Road 544, Block 432'),
	('amina.taher@bit.edu.bh', 'Muharraq', 'Road 581, Block 443'),
	('yousif.salman@bit.edu.bh', 'Riffa', 'Road 618, Block 454'),
	('reem.abdulla@bit.edu.bh', 'Isa Town', 'Road 655, Block 465'),
	('faisal.mansoor@bit.edu.bh', 'Hamad Town', 'Road 692, Block 476'),
	('dana.ebrahim@bit.edu.bh', 'Sitra', 'Road 729, Block 487'),
	('hamza.jaber@bit.edu.bh', 'A''ali', 'Road 766, Block 498'),
	('nada.sharif@bit.edu.bh', 'Budaiya', 'Road 803, Block 509'),
	('omar.qassim@bit.edu.bh', 'Jidhafs', 'Road 840, Block 520'),
	('hussain.ali@bit.edu.bh', 'Zallaq', 'Road 877, Block 531'),
	('sayed.jalal@bit.edu.bh', 'Sanabis', 'Road 914, Block 542'),
	('eman.habib@bit.edu.bh', 'Tubli', 'Road 951, Block 553'),
	('abbas.mirza@bit.edu.bh', 'Manama', 'Road 988, Block 564'),
	('mariam.fardan@bit.edu.bh', 'Muharraq', 'Road 1025, Block 575'),
	('yaqoob.isa@bit.edu.bh', 'Riffa', 'Road 1062, Block 586'),
	('kawther.jawad@bit.edu.bh', 'Isa Town', 'Road 1099, Block 597'),
	('rashed.bucheeri@bit.edu.bh', 'Hamad Town', 'Road 1136, Block 608'),
	('ghadeer.saeed@bit.edu.bh', 'Sitra', 'Road 1173, Block 619'),
	('mohamed.shehab@bit.edu.bh', 'A''ali', 'Road 1210, Block 630'),
	('sara.matar@bit.edu.bh', 'Budaiya', 'Road 1247, Block 641'),
	('ahmed.aradi@bit.edu.bh', 'Jidhafs', 'Road 1284, Block 652'),
	('fatema.nooh@bit.edu.bh', 'Zallaq', 'Road 1321, Block 663'),
	('isa.dhaif@bit.edu.bh', 'Sanabis', 'Road 1358, Block 674'),
	('zahra.hilal@bit.edu.bh', 'Tubli', 'Road 1395, Block 685'),
	('ali.mahroos@bit.edu.bh', 'Manama', 'Road 1432, Block 696')
) v(email, city, street)
JOIN users u ON u.email = v.email;

-- Advisers all belong to the IT department.
INSERT INTO advisers (ID, user_id, department_id)
SELECT v.adviser_id, u.ID, @dept
FROM (VALUES
	('202001001', 'hassan.ali@bit.edu.bh'),
	('202101002', 'noor.saleh@bit.edu.bh'),
	('201001100', 'khalid.yusuf@bit.edu.bh'),
	('201101101', 'layla.hamad@bit.edu.bh'),
	('201201102', 'mahmood.kadhem@bit.edu.bh'),
	('201301103', 'huda.rashid@bit.edu.bh'),
	('201401104', 'jassim.nasser@bit.edu.bh'),
	('201501105', 'amina.taher@bit.edu.bh'),
	('201601106', 'yousif.salman@bit.edu.bh'),
	('201701107', 'reem.abdulla@bit.edu.bh'),
	('201801108', 'faisal.mansoor@bit.edu.bh'),
	('201901109', 'dana.ebrahim@bit.edu.bh'),
	('201001110', 'hamza.jaber@bit.edu.bh'),
	('201101111', 'nada.sharif@bit.edu.bh'),
	('201201112', 'omar.qassim@bit.edu.bh')
) v(adviser_id, email)
JOIN users u ON u.email = v.email;

-- Students with their track and adviser. Maryam Isa is left without an adviser for the Assign Advisees page.
INSERT INTO students (ID, user_id, specializations_id, adviser_id)
SELECT v.student_id, u.ID, s.ID, v.adviser_id
FROM (VALUES
	('202301234', 'fatima.ahmed@bit.edu.bh', 'Database', '202001001'),
	('202301118', 'ali.hasan@bit.edu.bh', 'Programming', '202001001'),
	('202302045', 'zainab.mahdi@bit.edu.bh', 'Cybersecurity', '202001001'),
	('202302210', 'maryam.isa@bit.edu.bh', 'Database', NULL),
	('202403300', 'hussain.ali@bit.edu.bh', 'Programming', '202101002'),
	('202504317', 'sayed.jalal@bit.edu.bh', 'Networking', '202101002'),
	('202403334', 'eman.habib@bit.edu.bh', 'Cybersecurity', '202101002'),
	('202404351', 'abbas.mirza@bit.edu.bh', 'Database', '202101002'),
	('202503368', 'mariam.fardan@bit.edu.bh', 'Programming', '201001100'),
	('202404385', 'yaqoob.isa@bit.edu.bh', 'Networking', '201101101'),
	('202503402', 'kawther.jawad@bit.edu.bh', 'Database', '201201102'),
	('202504419', 'rashed.bucheeri@bit.edu.bh', 'Cybersecurity', '201301103'),
	('202403436', 'ghadeer.saeed@bit.edu.bh', 'Programming', '201401104'),
	('202504453', 'mohamed.shehab@bit.edu.bh', 'Networking', '201501105'),
	('202403470', 'sara.matar@bit.edu.bh', 'Database', '201601106'),
	('202604487', 'ahmed.aradi@bit.edu.bh', 'Programming', '201701107'),
	('202503504', 'fatema.nooh@bit.edu.bh', 'Cybersecurity', '201801108'),
	('202404521', 'isa.dhaif@bit.edu.bh', 'Networking', '201901109'),
	('202503538', 'zahra.hilal@bit.edu.bh', 'Database', '201001110'),
	('202404555', 'ali.mahroos@bit.edu.bh', 'Programming', '201101111')
) v(student_id, email, track, adviser_id)
JOIN users u ON u.email = v.email
JOIN specializations s ON s.name = v.track;

-- Course catalog: 9 core courses shared by every track and 8 track courses.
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

-- Requisite rules. PRE must be completed first; CO can be completed, in progress or taken in the same plan.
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
	('IT7090', 'IT6030', 'PRE'),
	('IT7090', 'IT6005', 'PRE'),
	('IT7022', 'IT7021', 'CO')
) v(course, required, type)
JOIN courses c ON c.code = v.course
JOIN courses r ON r.code = v.required;

-- Semesters from Fall 2020 to Fall 2027. Number 1 is the spring semester and 2 is the fall semester.
INSERT INTO semesters (year, semester_number, start_date, end_date) VALUES
	(2020, 2, '2020-09-13', '2021-01-14'),
	(2021, 1, '2021-01-24', '2021-05-27'),
	(2021, 2, '2021-09-12', '2022-01-13'),
	(2022, 1, '2022-01-23', '2022-05-26'),
	(2022, 2, '2022-09-11', '2023-01-12'),
	(2023, 1, '2023-01-22', '2023-05-25'),
	(2023, 2, '2023-09-10', '2024-01-11'),
	(2024, 1, '2024-01-21', '2024-05-30'),
	(2024, 2, '2024-09-15', '2025-01-15'),   
	(2025, 1, '2025-01-26', '2025-05-30'),   
	(2025, 2, '2025-09-14', '2026-01-14'),   
	(2026, 1, '2026-01-25', '2026-05-29'),  
	(2026, 2, '2026-09-13', '2027-01-13'),  
	(2027, 1, '2027-01-24', '2027-05-30'),
	(2027, 2, '2027-09-12', '2028-01-13');   

-- Courses offered in Spring 2027 (next semester) and Fall 2026 (this semester).
INSERT INTO course_offerings (course_id, semester_id)
SELECT c.ID, s.ID
FROM courses c CROSS JOIN semesters s
WHERE s.year = 2027 AND s.semester_number = 1
  AND c.code IN ('IT7002', 'IT6005', 'IT7003', 'IT7041', 'IT7021', 'IT6010', 'IT6030');

INSERT INTO course_offerings (course_id, semester_id)
SELECT c.ID, s.ID
FROM courses c CROSS JOIN semesters s
WHERE s.year = 2026 AND s.semester_number = 2
  AND c.code IN ('IT5001', 'IT5003', 'IT6001', 'IT6002', 'IT6005', 'IT6010', 'IT6021', 'IT6030', 'IT7002', 'IT7003', 'IT7021', 'IT7031', 'IT7090');

-- Course history for the original four students.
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

-- Fatima's Spring 2027 plan, waiting for Hassan Ali to review it.
DECLARE @plan UNIQUEIDENTIFIER = NEWID();
INSERT INTO course_plan (ID, semester_id, student_id, status)
SELECT @plan, s.ID, '202301234', NULL
FROM semesters s WHERE s.year = 2027 AND s.semester_number = 1;

INSERT INTO course_plan_items (plan_id, course_id)
SELECT @plan, c.ID FROM courses c WHERE c.code IN ('IT7002', 'IT7003', 'IT6005');

-- Course history for the new students: completed and failed courses in past semesters, in-progress courses this semester.
INSERT INTO enrollments (course_id, student_id, semester_id, grade, status)
SELECT c.ID, v.student, s.ID, v.grade, v.status
FROM (VALUES
	('IT5001', '202403300', 2024, 2, 'A', 'completed'),
	('MA5002', '202403300', 2024, 2, 'B+', 'completed'),
	('IT5003', '202403300', 2025, 1, 'C', 'completed'),
	('IT5004', '202403300', 2025, 1, 'B', 'completed'),
	('IT6001', '202403300', 2025, 2, 'B+', 'completed'),
	('IT6002', '202403300', 2025, 2, 'C+', 'completed'),
	('IT6005', '202403300', 2026, 1, 'A', 'completed'),
	('IT6021', '202403300', 2026, 1, 'B+', 'completed'),
	('IT6030', '202403300', 2026, 2, NULL, 'in-progress'),
	('IT6010', '202403300', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202504317', 2025, 1, 'B-', 'completed'),
	('MA5002', '202504317', 2025, 1, 'A-', 'completed'),
	('IT5003', '202504317', 2025, 2, 'A', 'completed'),
	('IT5004', '202504317', 2025, 2, 'B+', 'completed'),
	('IT6001', '202504317', 2026, 1, 'A', 'completed'),
	('IT6021', '202504317', 2026, 1, 'A-', 'completed'),
	('IT6005', '202504317', 2026, 2, NULL, 'in-progress'),
	('IT6002', '202504317', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202403334', 2024, 2, 'A', 'completed'),
	('MA5002', '202403334', 2024, 2, 'B', 'completed'),
	('IT5003', '202403334', 2025, 1, 'B', 'completed'),
	('IT5004', '202403334', 2025, 1, 'B+', 'completed'),
	('IT6001', '202403334', 2025, 2, 'A-', 'completed'),
	('IT6021', '202403334', 2025, 2, 'C+', 'completed'),
	('IT6005', '202403334', 2026, 1, 'B', 'completed'),
	('IT6002', '202403334', 2026, 1, 'C', 'completed'),
	('IT7031', '202403334', 2026, 2, NULL, 'in-progress'),
	('IT6030', '202403334', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202404351', 2024, 1, 'B-', 'completed'),
	('MA5002', '202404351', 2024, 1, 'C+', 'completed'),
	('IT5003', '202404351', 2024, 2, 'C+', 'completed'),
	('IT5004', '202404351', 2024, 2, 'B+', 'completed'),
	('IT6001', '202404351', 2025, 1, 'F', 'failed'),
	('IT6002', '202404351', 2025, 1, 'A-', 'completed'),
	('IT6001', '202404351', 2025, 2, 'A', 'completed'),
	('IT6005', '202404351', 2025, 2, 'A', 'completed'),
	('IT6021', '202404351', 2026, 1, 'B+', 'completed'),
	('IT7002', '202404351', 2026, 1, 'B+', 'completed'),
	('IT7003', '202404351', 2026, 2, NULL, 'in-progress'),
	('IT6030', '202404351', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202503368', 2025, 2, 'A', 'completed'),
	('MA5002', '202503368', 2025, 2, 'B+', 'completed'),
	('IT5003', '202503368', 2026, 1, 'B', 'completed'),
	('IT5004', '202503368', 2026, 1, 'A', 'completed'),
	('IT6001', '202503368', 2026, 2, NULL, 'in-progress'),
	('IT6002', '202503368', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202404385', 2024, 2, 'F', 'failed'),
	('MA5002', '202404385', 2024, 2, 'B-', 'completed'),
	('IT5001', '202404385', 2025, 1, 'B-', 'completed'),
	('IT5003', '202404385', 2025, 1, 'C', 'completed'),
	('IT5004', '202404385', 2025, 2, 'C', 'completed'),
	('IT6021', '202404385', 2025, 2, 'B+', 'completed'),
	('IT6001', '202404385', 2026, 1, 'C', 'completed'),
	('IT6005', '202404385', 2026, 1, 'C+', 'completed'),
	('IT6002', '202404385', 2026, 2, NULL, 'in-progress'),
	('IT7021', '202404385', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202503402', 2025, 1, 'B+', 'completed'),
	('MA5002', '202503402', 2025, 1, 'B+', 'completed'),
	('IT5003', '202503402', 2025, 2, 'A-', 'completed'),
	('IT5004', '202503402', 2025, 2, 'B-', 'completed'),
	('IT6001', '202503402', 2026, 1, 'C+', 'completed'),
	('IT6002', '202503402', 2026, 1, 'A', 'completed'),
	('IT6005', '202503402', 2026, 2, NULL, 'in-progress'),
	('IT6021', '202503402', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202504419', 2025, 1, 'B', 'completed'),
	('MA5002', '202504419', 2025, 1, 'A-', 'completed'),
	('IT5003', '202504419', 2025, 2, 'B+', 'completed'),
	('IT5004', '202504419', 2025, 2, 'C+', 'completed'),
	('IT6001', '202504419', 2026, 1, 'B', 'completed'),
	('IT6021', '202504419', 2026, 1, 'F', 'failed'),
	('IT6021', '202504419', 2026, 2, NULL, 'in-progress'),
	('IT6005', '202504419', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202403436', 2024, 1, 'C', 'completed'),
	('MA5002', '202403436', 2024, 1, 'B+', 'completed'),
	('IT5003', '202403436', 2024, 2, 'C', 'completed'),
	('IT5004', '202403436', 2024, 2, 'A-', 'completed'),
	('IT6001', '202403436', 2025, 1, 'B', 'completed'),
	('IT6002', '202403436', 2025, 1, 'A', 'completed'),
	('IT6005', '202403436', 2025, 2, 'A-', 'completed'),
	('IT6021', '202403436', 2025, 2, 'F', 'failed'),
	('IT6021', '202403436', 2026, 1, 'B', 'completed'),
	('IT6030', '202403436', 2026, 1, 'B+', 'completed'),
	('IT6010', '202403436', 2026, 2, NULL, 'in-progress'),
	('IT7090', '202403436', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202504453', 2025, 2, 'B-', 'completed'),
	('MA5002', '202504453', 2025, 2, 'B-', 'completed'),
	('IT5003', '202504453', 2026, 1, 'A-', 'completed'),
	('IT5004', '202504453', 2026, 1, 'A', 'completed'),
	('IT6001', '202504453', 2026, 2, NULL, 'in-progress'),
	('IT6021', '202504453', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202403470', 2024, 2, 'A-', 'completed'),
	('MA5002', '202403470', 2024, 2, 'A', 'completed'),
	('IT5003', '202403470', 2025, 1, 'B+', 'completed'),
	('IT5004', '202403470', 2025, 1, 'B+', 'completed'),
	('IT6001', '202403470', 2025, 2, 'A', 'completed'),
	('IT6002', '202403470', 2025, 2, 'B', 'completed'),
	('IT6005', '202403470', 2026, 1, 'A', 'completed'),
	('IT6021', '202403470', 2026, 1, 'B-', 'completed'),
	('IT7002', '202403470', 2026, 2, NULL, 'in-progress'),
	('IT7003', '202403470', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202604487', 2026, 1, 'F', 'failed'),
	('MA5002', '202604487', 2026, 1, 'B+', 'completed'),
	('IT5001', '202604487', 2026, 2, NULL, 'in-progress'),
	('IT5003', '202604487', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202503504', 2025, 1, 'A', 'completed'),
	('MA5002', '202503504', 2025, 1, 'B+', 'completed'),
	('IT5003', '202503504', 2025, 2, 'B+', 'completed'),
	('IT5004', '202503504', 2025, 2, 'A', 'completed'),
	('IT6001', '202503504', 2026, 1, 'F', 'failed'),
	('IT6021', '202503504', 2026, 1, 'C+', 'completed'),
	('IT6001', '202503504', 2026, 2, NULL, 'in-progress'),
	('IT6005', '202503504', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202404521', 2024, 2, 'C+', 'completed'),
	('MA5002', '202404521', 2024, 2, 'C+', 'completed'),
	('IT5003', '202404521', 2025, 1, 'B+', 'completed'),
	('IT5004', '202404521', 2025, 1, 'B', 'completed'),
	('IT6001', '202404521', 2025, 2, 'A', 'completed'),
	('IT6021', '202404521', 2025, 2, 'B', 'completed'),
	('IT6005', '202404521', 2026, 1, 'C', 'completed'),
	('IT6002', '202404521', 2026, 1, 'F', 'failed'),
	('IT6002', '202404521', 2026, 2, NULL, 'in-progress'),
	('IT7021', '202404521', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202503538', 2025, 2, 'B', 'completed'),
	('MA5002', '202503538', 2025, 2, 'B+', 'completed'),
	('IT5003', '202503538', 2026, 1, 'B', 'completed'),
	('IT5004', '202503538', 2026, 1, 'B+', 'completed'),
	('IT6001', '202503538', 2026, 2, NULL, 'in-progress'),
	('IT6002', '202503538', 2026, 2, NULL, 'in-progress'),
	('IT5001', '202404555', 2024, 1, 'B+', 'completed'),
	('MA5002', '202404555', 2024, 1, 'B-', 'completed'),
	('IT5003', '202404555', 2024, 2, 'C+', 'completed'),
	('IT5004', '202404555', 2024, 2, 'B-', 'completed'),
	('IT6001', '202404555', 2025, 1, 'B+', 'completed'),
	('IT6002', '202404555', 2025, 1, 'A', 'completed'),
	('IT6005', '202404555', 2025, 2, 'F', 'failed'),
	('IT6021', '202404555', 2025, 2, 'C+', 'completed'),
	('IT6005', '202404555', 2026, 1, 'B+', 'completed'),
	('IT6030', '202404555', 2026, 1, 'B+', 'completed'),
	('IT6010', '202404555', 2026, 2, NULL, 'in-progress'),
	('IT7090', '202404555', 2026, 2, NULL, 'in-progress')
) v(code, student, yr, num, grade, status)
JOIN courses c ON c.code = v.code
JOIN semesters s ON s.year = v.yr AND s.semester_number = v.num;

-- Course plans: approved plans for this semester, and pending, approved and declined plans for next semester.
INSERT INTO course_plan (semester_id, student_id, status, adviser_remarks, submitted_at)
SELECT s.ID, v.student, v.status, v.remarks, v.submitted
FROM (VALUES
	('202403300', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-10 10:00:00'),
	('202504317', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-11 10:01:00'),
	('202504317', 2027, 1, 'approved', 'Approved as submitted.', '2026-12-02 09:07:00'),
	('202403334', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-12 10:02:00'),
	('202404351', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-13 10:03:00'),
	('202404351', 2027, 1, 'declined', 'Please swap one course for a core course you still need, then resubmit.', '2026-12-04 09:21:00'),
	('202503368', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-14 10:04:00'),
	('202503368', 2027, 1, NULL, NULL, '2026-12-05 09:28:00'),
	('202404385', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-15 10:05:00'),
	('202404385', 2027, 1, 'approved', 'Approved. Keep your grades up in the track courses.', '2026-12-06 09:35:00'),
	('202503402', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-16 10:06:00'),
	('202503402', 2027, 1, NULL, NULL, '2026-12-07 09:42:00'),
	('202504419', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-17 10:07:00'),
	('202504419', 2027, 1, 'approved', 'Approved as submitted.', '2026-12-08 09:49:00'),
	('202403436', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-18 10:08:00'),
	('202504453', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-19 10:09:00'),
	('202504453', 2027, 1, 'declined', 'Too heavy for one semester. Drop one course and resubmit.', '2026-12-10 09:03:00'),
	('202403470', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-20 10:10:00'),
	('202403470', 2027, 1, NULL, NULL, '2026-12-11 09:10:00'),
	('202604487', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-21 10:11:00'),
	('202503504', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-22 10:12:00'),
	('202404521', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-23 10:13:00'),
	('202404521', 2027, 1, 'approved', 'Approved. Keep your grades up in the track courses.', '2026-12-14 09:31:00'),
	('202503538', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-24 10:14:00'),
	('202503538', 2027, 1, 'declined', 'Too heavy for one semester. Drop one course and resubmit.', '2026-12-15 09:38:00'),
	('202404555', 2026, 2, 'approved', 'Approved before the semester started.', '2026-08-25 10:15:00')
) v(student, yr, num, status, remarks, submitted)
JOIN semesters s ON s.year = v.yr AND s.semester_number = v.num;

-- The courses inside each plan, matched to the plan by student and semester.
INSERT INTO course_plan_items (plan_id, course_id)
SELECT p.ID, c.ID
FROM (VALUES
	('202403300', 2026, 2, 'IT6030'),
	('202403300', 2026, 2, 'IT6010'),
	('202504317', 2026, 2, 'IT6005'),
	('202504317', 2026, 2, 'IT6002'),
	('202504317', 2027, 1, 'IT7021'),
	('202504317', 2027, 1, 'IT6030'),
	('202403334', 2026, 2, 'IT7031'),
	('202403334', 2026, 2, 'IT6030'),
	('202404351', 2026, 2, 'IT7003'),
	('202404351', 2026, 2, 'IT6030'),
	('202404351', 2027, 1, 'IT7041'),
	('202503368', 2026, 2, 'IT6001'),
	('202503368', 2026, 2, 'IT6002'),
	('202503368', 2027, 1, 'IT6005'),
	('202404385', 2026, 2, 'IT6002'),
	('202404385', 2026, 2, 'IT7021'),
	('202404385', 2027, 1, 'IT6030'),
	('202503402', 2026, 2, 'IT6005'),
	('202503402', 2026, 2, 'IT6021'),
	('202503402', 2027, 1, 'IT7002'),
	('202503402', 2027, 1, 'IT7003'),
	('202503402', 2027, 1, 'IT6030'),
	('202504419', 2026, 2, 'IT6021'),
	('202504419', 2026, 2, 'IT6005'),
	('202504419', 2027, 1, 'IT6030'),
	('202403436', 2026, 2, 'IT6010'),
	('202403436', 2026, 2, 'IT7090'),
	('202504453', 2026, 2, 'IT6001'),
	('202504453', 2026, 2, 'IT6021'),
	('202504453', 2027, 1, 'IT6005'),
	('202403470', 2026, 2, 'IT7002'),
	('202403470', 2026, 2, 'IT7003'),
	('202403470', 2027, 1, 'IT6030'),
	('202604487', 2026, 2, 'IT5001'),
	('202604487', 2026, 2, 'IT5003'),
	('202503504', 2026, 2, 'IT6001'),
	('202503504', 2026, 2, 'IT6005'),
	('202404521', 2026, 2, 'IT6002'),
	('202404521', 2026, 2, 'IT7021'),
	('202404521', 2027, 1, 'IT6030'),
	('202503538', 2026, 2, 'IT6001'),
	('202503538', 2026, 2, 'IT6002'),
	('202503538', 2027, 1, 'IT6005'),
	('202404555', 2026, 2, 'IT6010'),
	('202404555', 2026, 2, 'IT7090')
) v(student, yr, num, code)
JOIN semesters s ON s.year = v.yr AND s.semester_number = v.num
JOIN course_plan p ON p.student_id = v.student AND p.semester_id = s.ID
JOIN courses c ON c.code = v.code;

-- Sessions from earlier logins. They have all expired, so nobody is signed in when the app starts.
INSERT INTO sessions (user_id, token, expires_at)
SELECT u.ID, v.token, v.expires
FROM (VALUES
	('sara.jaffar@bit.edu.bh', '9920451A390D3A6ACBAC344BE4C8666FFC43869DBD5F853B6E24C9E248081100', '2026-09-01 08:30:00'),
	('hassan.ali@bit.edu.bh', 'CAF35556A9ECE2C78CFEF8EA7D41B7B4302BA9522BF3A2D8D075F042965EB37F', '2026-10-02 09:30:00'),
	('noor.saleh@bit.edu.bh', '5FA595AC77DD2BE3F46F394FF03EE676E23808AF413745611DCBA7A7C7547F46', '2026-11-03 10:30:00'),
	('fatima.ahmed@bit.edu.bh', '044FC887D803A39B6A7980CDB7027C6699D9367FA820CDE045AA2D32140D50B2', '2026-09-04 11:30:00'),
	('ali.hasan@bit.edu.bh', 'BB3C12DD03C54012272B86E6AC6560EED2C75FEC26C22B4C3AB3E3A947CEFBEF', '2026-10-05 12:30:00'),
	('zainab.mahdi@bit.edu.bh', '8CBB80190FB552139B1520E46C89CF021E6E635734B33497307290761A837350', '2026-11-06 13:30:00'),
	('maryam.isa@bit.edu.bh', '7FE24D4A18C8105C41C525A40C878653FF56AF2B469AEEFC3BFA77D6F78336B3', '2026-09-07 14:30:00'),
	('ahmed.mansoor@bit.edu.bh', 'A48BA9B869D4B8DB2E30562A7D8E465418A099D1B2593E30A25DAB2EEA36A802', '2026-10-08 15:30:00'),
	('khalid.yusuf@bit.edu.bh', '7604C19153838C88F230156E6BDF9F75C5509C2BD2CF920B2291351471A5C97C', '2026-11-09 16:30:00'),
	('layla.hamad@bit.edu.bh', '9EDAF306E70D6FDB371911FAFA4502EECFCE09C0D7D1FA0BF2CA3439EEC0D3A4', '2026-09-10 17:30:00'),
	('mahmood.kadhem@bit.edu.bh', 'C051BF3FA77A218B628C030F34F6B1A658B663ADDCE24DF4EB4D53D754E2EE47', '2026-10-11 08:30:00'),
	('huda.rashid@bit.edu.bh', 'AFCB3F23332CC0392D5332035CEF0576BE5646DCB5E642A6633D037830E0102E', '2026-11-12 09:30:00'),
	('jassim.nasser@bit.edu.bh', 'E9013E3869855FEEE960319B2E9CAF449F73AF131167F7162E064715F15833C3', '2026-09-13 10:30:00'),
	('amina.taher@bit.edu.bh', '8D5516B1D71A40EF52197DE2A821C7D370FA05E6D522D09BD1BB9C2E8254DC4E', '2026-10-14 11:30:00'),
	('yousif.salman@bit.edu.bh', 'F80F7988AAF97C20BBF13F4ED20900D2DAF8CEEFC6163CD8A10714B21E6A2B4D', '2026-11-15 12:30:00'),
	('reem.abdulla@bit.edu.bh', '05628D3E87BEEB288F0A1867C53B7AEB3754011845DCEA80C7AEB39E1EFFDC6D', '2026-09-16 13:30:00')
) v(email, token, expires)
JOIN users u ON u.email = v.email;

SELECT 'users' AS [table], COUNT(*) AS [rows] FROM users
UNION ALL SELECT 'addresses', COUNT(*) FROM addresses
UNION ALL SELECT 'sessions', COUNT(*) FROM sessions
UNION ALL SELECT 'advisers', COUNT(*) FROM advisers
UNION ALL SELECT 'students', COUNT(*) FROM students
UNION ALL SELECT 'courses', COUNT(*) FROM courses
UNION ALL SELECT 'course_prerequisite', COUNT(*) FROM course_prerequisite
UNION ALL SELECT 'semesters', COUNT(*) FROM semesters
UNION ALL SELECT 'course_offerings', COUNT(*) FROM course_offerings
UNION ALL SELECT 'enrollments', COUNT(*) FROM enrollments
UNION ALL SELECT 'course_plan', COUNT(*) FROM course_plan
UNION ALL SELECT 'course_plan_items', COUNT(*) FROM course_plan_items;
