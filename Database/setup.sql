CREATE DATABASE IF NOT EXISTS employee_db;
USE employee_db;

DROP TABLE IF EXISTS employees;

CREATE TABLE employees (
    id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    department VARCHAR(100) NOT NULL,
    position VARCHAR(100) NOT NULL,
    salary DECIMAL(12, 2) NOT NULL DEFAULT 0
);

INSERT INTO employees (full_name, email, department, position, salary) VALUES
('Nguyen Van An', 'an.nguyen@company.com', 'Engineering', 'Backend Developer', 18000000),
('Tran Thi Binh', 'binh.tran@company.com', 'HR', 'HR Specialist', 14000000),
('Le Minh Cuong', 'cuong.le@company.com', 'Engineering', 'QA Engineer', 15000000);
