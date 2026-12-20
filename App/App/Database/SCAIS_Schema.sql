-- SCAIS database schema (SQL Server LocalDB, third normal form).
-- Tables are dropped in reverse dependency order so the script can be run again.

DROP TABLE IF EXISTS course_plan_items;
DROP TABLE IF EXISTS course_plan;
DROP TABLE IF EXISTS enrollments;
DROP TABLE IF EXISTS course_offerings;
DROP TABLE IF EXISTS course_prerequisite;
DROP TABLE IF EXISTS courses;
DROP TABLE IF EXISTS semesters;
DROP TABLE IF EXISTS students;
DROP TABLE IF EXISTS advisers;
DROP TABLE IF EXISTS specializations;
DROP TABLE IF EXISTS departments;
DROP TABLE IF EXISTS sessions;
DROP TABLE IF EXISTS addresses;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS users_type;

-- Lookup table of roles: 1 admin, 2 adviser, 3 student.
CREATE TABLE users_type (
	ID INT PRIMARY KEY,
	type_name VARCHAR(15) NOT NULL UNIQUE
);

-- Every account. password holds a SHA-256 hash, never the plain password.
CREATE TABLE users (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	first_name VARCHAR(15) NOT NULL,
	last_name VARCHAR(15) NOT NULL,
	email VARCHAR(100) NOT NULL UNIQUE,
	phone VARCHAR(20) NOT NULL UNIQUE,
	DOB DATE NOT NULL,
	password VARCHAR(255) NOT NULL,          
	user_type_id INT NOT NULL,
	FOREIGN KEY (user_type_id) REFERENCES users_type(ID)
);

-- Postal addresses, one or more per user.
CREATE TABLE addresses (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	user_id UNIQUEIDENTIFIER NOT NULL,
	country VARCHAR(60) NOT NULL,
	city VARCHAR(60) NOT NULL,
	street VARCHAR(100) NOT NULL,
	FOREIGN KEY (user_id) REFERENCES users(ID)
);

-- 24-hour login sessions. token holds a SHA-256 hash of the token saved on the user's computer.
CREATE TABLE sessions (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	user_id UNIQUEIDENTIFIER NOT NULL,
	token VARCHAR(255) NOT NULL,
	expires_at DATETIME2 NOT NULL,
	UNIQUE (user_id, token),
	FOREIGN KEY (user_id) REFERENCES users(ID)
);

-- University departments that advisers belong to.
CREATE TABLE departments (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	name VARCHAR(60) NOT NULL UNIQUE
);

-- Specialization tracks such as Programming, Networking, Cybersecurity and Database.
CREATE TABLE specializations (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	name VARCHAR(45) NOT NULL UNIQUE
);

-- Adviser details for users with the adviser role (one row per adviser user).
CREATE TABLE advisers (
	ID VARCHAR(20) PRIMARY KEY,             
	user_id UNIQUEIDENTIFIER NOT NULL UNIQUE,
	department_id UNIQUEIDENTIFIER NOT NULL,
	FOREIGN KEY (user_id) REFERENCES users(ID),
	FOREIGN KEY (department_id) REFERENCES departments(ID)
);

-- Student details for users with the student role. adviser_id is NULL until an adviser is assigned.
CREATE TABLE students (
	ID VARCHAR(20) PRIMARY KEY,               
	user_id UNIQUEIDENTIFIER NOT NULL UNIQUE,
	specializations_id UNIQUEIDENTIFIER NOT NULL,
	adviser_id VARCHAR(20) NULL,              
	FOREIGN KEY (user_id) REFERENCES users(ID),
	FOREIGN KEY (specializations_id) REFERENCES specializations(ID),
	FOREIGN KEY (adviser_id) REFERENCES advisers(ID)
);

-- Course catalog. A NULL specialization means a core course shared by every track.
CREATE TABLE courses (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	name VARCHAR(45) NOT NULL UNIQUE,
	code VARCHAR(10) NOT NULL UNIQUE,         
	specialization UNIQUEIDENTIFIER NULL,     
	FOREIGN KEY (specialization) REFERENCES specializations(ID)
);

-- Requisite rules between courses: PRE must be completed first, CO can be taken in the same semester.
CREATE TABLE course_prerequisite (
	course_id UNIQUEIDENTIFIER NOT NULL,
	prereq_course_id UNIQUEIDENTIFIER NOT NULL,
	type VARCHAR(3) NOT NULL DEFAULT 'PRE' CHECK (type IN ('PRE', 'CO')),
	PRIMARY KEY (course_id, prereq_course_id),
	CHECK (course_id <> prereq_course_id),
	FOREIGN KEY (course_id) REFERENCES courses(ID),
	FOREIGN KEY (prereq_course_id) REFERENCES courses(ID)
);

-- Academic semesters. semester_number 1 is spring and 2 is fall.
CREATE TABLE semesters (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	year INT NOT NULL,
	semester_number INT NOT NULL,             
	start_date DATE NOT NULL,
	end_date DATE NOT NULL,
	UNIQUE (year, semester_number),
	CHECK (end_date > start_date)
);

-- Which courses are offered in which semester.
CREATE TABLE course_offerings (
	course_id UNIQUEIDENTIFIER NOT NULL,
	semester_id UNIQUEIDENTIFIER NOT NULL,
	PRIMARY KEY (course_id, semester_id),
	FOREIGN KEY (course_id) REFERENCES courses(ID),
	FOREIGN KEY (semester_id) REFERENCES semesters(ID)
);

-- Each student's attempt at a course in a semester, with grade and status.
CREATE TABLE enrollments (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	course_id UNIQUEIDENTIFIER NOT NULL,
	student_id VARCHAR(20) NOT NULL,
	semester_id UNIQUEIDENTIFIER NOT NULL,
	grade VARCHAR(2) NULL,
	status VARCHAR(15) NOT NULL CHECK (status IN ('completed', 'pending', 'in-progress', 'failed')),
	UNIQUE (course_id, student_id, semester_id),   
	FOREIGN KEY (course_id) REFERENCES courses(ID),
	FOREIGN KEY (student_id) REFERENCES students(ID),
	FOREIGN KEY (semester_id) REFERENCES semesters(ID)
);

-- A student's course plan for a semester. status is NULL while it waits for the adviser.
CREATE TABLE course_plan (
	ID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	semester_id UNIQUEIDENTIFIER NOT NULL,
	student_id VARCHAR(20) NOT NULL,
	status VARCHAR(15) NULL CHECK (status IN ('approved', 'declined')),  
	adviser_remarks VARCHAR(500) NULL,
	submitted_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
	FOREIGN KEY (semester_id) REFERENCES semesters(ID),
	FOREIGN KEY (student_id) REFERENCES students(ID)
);

-- The courses inside each course plan.
CREATE TABLE course_plan_items (
	plan_id UNIQUEIDENTIFIER NOT NULL,
	course_id UNIQUEIDENTIFIER NOT NULL,
	PRIMARY KEY (plan_id, course_id),        
	FOREIGN KEY (plan_id) REFERENCES course_plan(ID),
	FOREIGN KEY (course_id) REFERENCES courses(ID)
);
