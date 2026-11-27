-- =====================================================================
-- ELOMS - 02_seed_data.sql : sample data for typical use cases.
-- Run after 01_create_database.sql.
--
-- DEMO ACCOUNTS (demo only, never use in production)
--   Password for every seeded account: Demo@1234   (stored hashed with PasswordHasher<User>)
--   admin          Admin (HR)
--   manager.it     Manager, IT department
--   employee.juan  Employee, IT department
--   employee.inactive  inactive account (used by the login tests)
--
-- Request dates are relative to the Monday of the current week, so the data always
-- looks recent whenever the script is run.
-- =====================================================================
USE eloms_db;

SET @mon := DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY);  -- Monday of this week
SET @yr  := YEAR(CURDATE());

-- ---------------------------------------------------------------------
-- Departments (4)
-- ---------------------------------------------------------------------
INSERT INTO departments (id, name, description) VALUES
 (1, 'Information Technology', 'Software development, QA, network and IT support'),
 (2, 'Human Resources',        'Recruitment, employee relations and HR administration'),
 (3, 'Finance',                'Accounting, payroll and budgeting'),
 (4, 'Operations',             'Day-to-day business operations');

-- ---------------------------------------------------------------------
-- Employees (12, including 3 managers and 1 inactive employee)
-- Managers are inserted first so manager_id can point to them.
-- ---------------------------------------------------------------------
INSERT INTO employees (id, employee_no, first_name, last_name, email, contact_no, position, employment_type, date_hired, department_id, manager_id, is_active) VALUES
 (1,  'EMP-0001', 'Ramon',    'Dela Cruz',  'ramon.delacruz@eloms.test',   '09171234501', 'IT Manager',            'Regular',      '2015-06-01', 1, NULL, 1),
 (2,  'EMP-0002', 'Liza',     'Santos',     'liza.santos@eloms.test',      '09171234502', 'HR Manager',            'Regular',      '2016-03-15', 2, NULL, 1),
 (3,  'EMP-0003', 'Carlo',    'Reyes',      'carlo.reyes@eloms.test',      '09171234503', 'Finance Manager',       'Regular',      '2014-09-01', 3, NULL, 1),
 (4,  'EMP-0004', 'Juan',     'Dela Pena',  'juan.delapena@eloms.test',    '09171234504', 'Software Developer',    'Regular',      '2021-01-11', 1, 1,    1),
 (5,  'EMP-0005', 'Maria',    'Garcia',     'maria.garcia@eloms.test',     '09171234505', 'QA Tester',             'Probationary', '2025-08-04', 1, 1,    1),
 (6,  'EMP-0006', 'Pedro',    'Villanueva', 'pedro.villanueva@eloms.test', '09171234506', 'Accountant',            'Regular',      '2019-05-20', 3, 3,    1),
 (7,  'EMP-0007', 'Ana',      'Lim',        'ana.lim@eloms.test',          '09171234507', 'HR Assistant',          'Contractual',  '2024-02-01', 2, 2,    1),
 (8,  'EMP-0008', 'Jose',     'Ramos',      'jose.ramos@eloms.test',       '09171234508', 'Network Administrator', 'Regular',      '2018-10-08', 1, 1,    1),
 (9,  'EMP-0009', 'Grace',    'Tan',        'grace.tan@eloms.test',        '09171234509', 'Payroll Officer',       'Regular',      '2020-07-13', 3, 3,    1),
 (10, 'EMP-0010', 'Mark',     'Bautista',   'mark.bautista@eloms.test',    '09171234510', 'Operations Staff',      'Probationary', '2025-11-03', 4, NULL, 1),
 (11, 'EMP-0011', 'Kristine', 'Flores',     'kristine.flores@eloms.test',  '09171234511', 'Operations Supervisor', 'Regular',      '2017-04-24', 4, NULL, 1),
 (12, 'EMP-0012', 'Leo',      'Navarro',    'leo.navarro@eloms.test',      '09171234512', 'IT Support',            'Contractual',  '2023-01-09', 1, 1,    0);

-- ---------------------------------------------------------------------
-- Users (1 admin, 3 managers, 9 employees). Hashes = "Demo@1234".
-- ---------------------------------------------------------------------
INSERT INTO users (id, username, password_hash, role, employee_id, is_active) VALUES
 (1,  'admin',             'AQAAAAIAAYagAAAAEFqG8W0a9Zkn3hRkzaJzng0JhId55xLEvF8V/F5k9ptSYRcM5+HMvMSNawahKjTd5g==', 'Admin',    NULL, 1),
 (2,  'manager.it',        'AQAAAAIAAYagAAAAEMh+8jYBfeDmgXuB0MUdiFAW7+hcZNTunpAyLkqlw20UGsSSRPDbFupbss7eGi9U0Q==', 'Manager',  1,    1),
 (3,  'manager.hr',        'AQAAAAIAAYagAAAAEI7x7apreYa9r1C/V5sVkkJ5btlv3XT0gj5lvPOkrNAnI7F/LUvS7NC2Kn7RHim7rA==', 'Manager',  2,    1),
 (4,  'manager.fin',       'AQAAAAIAAYagAAAAEE5BxY/Bp7xJk2M5GS+HgvuNaEFXMYHh8WBcKk74BbjWqf8y1ejfT0WOfrXI6flwww==', 'Manager',  3,    1),
 (5,  'employee.juan',     'AQAAAAIAAYagAAAAEHWbJ/n683fNXbuBheMq1Ljv++mt0G8ed7L7n2HMgHPR80g8AtalwO19raOEyWyxqA==', 'Employee', 4,    1),
 (6,  'employee.maria',    'AQAAAAIAAYagAAAAEPUFXPms5QCliazRAWWfQteWJIAH3IpWxF4RlyAnYPPkPaoiSd6gAvLn9qkBRNBkiQ==', 'Employee', 5,    1),
 (7,  'employee.pedro',    'AQAAAAIAAYagAAAAEIwcplZqXTGJyxJQaX20M29nqI8RJRnLg+gdP8CNQjILiUvKb1V1jAlkytw9bBHH3Q==', 'Employee', 6,    1),
 (8,  'employee.ana',      'AQAAAAIAAYagAAAAEJohjAKbVcga9mHbVzC+UwpSYacA7znbGYXLWdbW7JG0P7zLUwHRT5RoC2jTuCu+Cg==', 'Employee', 7,    1),
 (9,  'employee.jose',     'AQAAAAIAAYagAAAAEJJMxFVN0UmNqa/WcK+VX3dVoTdonnhKtzXR6Mp5HnUOreiINM6qwROQiXeRv179EQ==', 'Employee', 8,    1),
 (10, 'employee.grace',    'AQAAAAIAAYagAAAAEAt16TZQLkKHQKHYeMZKEXqc+7FMmtH43ciWAs9RDjVcLMPHm6avDvXLecghrTmCqg==', 'Employee', 9,    1),
 (11, 'employee.mark',     'AQAAAAIAAYagAAAAEJGbbKKnR6O4GiFSNts52DywVKljqrxGhklib6J2NQ1O38ql6ZdXyNQRv9tkCJrC4A==', 'Employee', 10,   1),
 (12, 'employee.kristine', 'AQAAAAIAAYagAAAAENTZeiNairawEtm7B8vZwwg73q8mRtL5tq5Ob5paSSSWEh7xXMUUDpoYE0v6hMnQOQ==', 'Employee', 11,   1),
 (13, 'employee.inactive', 'AQAAAAIAAYagAAAAEM957/Ee2qVVlduwnZYmzR/DqBhDgSxkW7/apXYnZO2K+o+j1bvhsBu8v8vAf7nm/w==', 'Employee', 12,   0);

-- ---------------------------------------------------------------------
-- Leave types (5)
-- ---------------------------------------------------------------------
INSERT INTO leave_types (id, name, default_days_per_year, is_paid, requires_attachment) VALUES
 (1, 'Vacation',            15.0, 1, 0),
 (2, 'Sick',                15.0, 1, 0),
 (3, 'Emergency',            5.0, 1, 0),
 (4, 'Maternity/Paternity', 105.0, 1, 1),
 (5, 'Bereavement',          3.0, 1, 0);

-- ---------------------------------------------------------------------
-- Leave balances for the current year: every employee x every leave type.
-- used_days is filled in below from the approved leave requests.
-- ---------------------------------------------------------------------
INSERT INTO leave_balances (employee_id, leave_type_id, year, allocated_days, used_days)
SELECT e.id, t.id, @yr, t.default_days_per_year, 0
FROM employees e CROSS JOIN leave_types t;

-- ---------------------------------------------------------------------
-- Leave requests (mix of Pending / Approved / Rejected / Cancelled)
-- Every range starts on a Monday offset, so total_days is easy to verify.
-- ---------------------------------------------------------------------
INSERT INTO leave_requests (employee_id, leave_type_id, start_date, end_date, total_days, reason, status, processed_by_user_id, processed_at, remarks) VALUES
 (4,  1, DATE_SUB(@mon, INTERVAL 28 DAY), DATE_SUB(@mon, INTERVAL 26 DAY), 3, 'Family trip to Bohol.',                         'Approved',  2, DATE_SUB(@mon, INTERVAL 33 DAY), 'Enjoy your trip.'),
 (4,  2, DATE_SUB(@mon, INTERVAL 14 DAY), DATE_SUB(@mon, INTERVAL 14 DAY), 1, 'Fever and flu, medical certificate available.', 'Approved',  2, DATE_SUB(@mon, INTERVAL 13 DAY), NULL),
 (4,  1, DATE_ADD(@mon, INTERVAL 14 DAY), DATE_ADD(@mon, INTERVAL 15 DAY), 2, 'Attending my sister''s wedding in Iloilo.',     'Pending',   NULL, NULL, NULL),
 (5,  3, DATE_SUB(@mon, INTERVAL 7 DAY),  DATE_SUB(@mon, INTERVAL 7 DAY),  1, 'House repair after a water leak.',              'Rejected',  2, DATE_SUB(@mon, INTERVAL 8 DAY), 'Release deadline that day; please file on another date.'),
 (5,  1, DATE_ADD(@mon, INTERVAL 21 DAY), DATE_ADD(@mon, INTERVAL 23 DAY), 3, 'Year-end vacation with family.',                'Pending',   NULL, NULL, NULL),
 (6,  1, DATE_SUB(@mon, INTERVAL 35 DAY), DATE_SUB(@mon, INTERVAL 31 DAY), 5, 'Out-of-town vacation.',                         'Approved',  4, DATE_SUB(@mon, INTERVAL 40 DAY), 'Approved. Please endorse pending reports.'),
 (6,  2, DATE_ADD(@mon, INTERVAL 7 DAY),  DATE_ADD(@mon, INTERVAL 7 DAY),  1, 'Scheduled dental surgery.',                     'Pending',   NULL, NULL, NULL),
 (7,  1, DATE_ADD(@mon, INTERVAL 28 DAY), DATE_ADD(@mon, INTERVAL 29 DAY), 2, 'Personal errands in the province.',             'Pending',   NULL, NULL, NULL),
 (7,  3, DATE_SUB(@mon, INTERVAL 21 DAY), DATE_SUB(@mon, INTERVAL 21 DAY), 1, 'Child was brought to the hospital.',            'Approved',  3, DATE_SUB(@mon, INTERVAL 21 DAY), 'Hope your child gets well soon.'),
 (8,  1, DATE_SUB(@mon, INTERVAL 10 DAY), DATE_SUB(@mon, INTERVAL 10 DAY), 1, 'Personal day.',                                 'Rejected',  2, DATE_SUB(@mon, INTERVAL 12 DAY), 'Network migration scheduled that day.'),
 (9,  5, DATE_SUB(@mon, INTERVAL 42 DAY), DATE_SUB(@mon, INTERVAL 40 DAY), 3, 'Death of my grandmother.',                      'Approved',  4, DATE_SUB(@mon, INTERVAL 42 DAY), 'Our condolences.'),
 (10, 1, DATE_ADD(@mon, INTERVAL 35 DAY), DATE_ADD(@mon, INTERVAL 36 DAY), 2, 'Attending a graduation ceremony.',              'Pending',   NULL, NULL, NULL),
 (1,  1, DATE_ADD(@mon, INTERVAL 42 DAY), DATE_ADD(@mon, INTERVAL 44 DAY), 3, 'Annual family vacation.',                       'Pending',   NULL, NULL, NULL),
 (4,  3, DATE_SUB(@mon, INTERVAL 49 DAY), DATE_SUB(@mon, INTERVAL 49 DAY), 1, 'Car trouble.',                                  'Cancelled', NULL, NULL, NULL);

-- Approved leave days are counted as used in the balance of that year.
UPDATE leave_balances b
JOIN (SELECT employee_id, leave_type_id, YEAR(start_date) AS yr, SUM(total_days) AS days
      FROM leave_requests WHERE status = 'Approved'
      GROUP BY employee_id, leave_type_id, YEAR(start_date)) a
  ON a.employee_id = b.employee_id AND a.leave_type_id = b.leave_type_id AND a.yr = b.year
SET b.used_days = a.days;

-- ---------------------------------------------------------------------
-- Overtime requests
-- ---------------------------------------------------------------------
INSERT INTO overtime_requests (employee_id, ot_date, start_time, end_time, hours, reason, status, processed_by_user_id, processed_at, remarks) VALUES
 (4,  DATE_SUB(@mon, INTERVAL 6 DAY),  '18:00', '21:00', 3.0, 'Production deployment of payroll module.', 'Approved', 2,    DATE_SUB(@mon, INTERVAL 5 DAY), NULL),
 (4,  DATE_SUB(@mon, INTERVAL 3 DAY),  '17:00', '19:30', 2.5, 'Fixing urgent bug reported by Finance.',   'Pending',  NULL, NULL, NULL),
 (5,  DATE_SUB(@mon, INTERVAL 5 DAY),  '18:00', '20:00', 2.0, 'Regression testing before release.',       'Rejected', 2,    DATE_SUB(@mon, INTERVAL 4 DAY), 'Testing can continue during office hours.'),
 (6,  DATE_SUB(@mon, INTERVAL 4 DAY),  '17:30', '21:30', 4.0, 'Month-end closing of books.',              'Approved', 4,    DATE_SUB(@mon, INTERVAL 3 DAY), 'Approved for month-end.'),
 (8,  DATE_SUB(@mon, INTERVAL 2 DAY),  '08:00', '16:00', 8.0, 'Weekend server room maintenance.',         'Pending',  NULL, NULL, NULL),
 (7,  DATE_SUB(@mon, INTERVAL 11 DAY), '17:00', '18:00', 1.0, 'Encoding new hire documents.',             'Pending',  NULL, NULL, NULL),
 (10, DATE_SUB(@mon, INTERVAL 9 DAY),  '18:00', '22:00', 4.0, 'Inventory count.',                         'Approved', 1,    DATE_SUB(@mon, INTERVAL 8 DAY), NULL),
 (9,  DATE_SUB(@mon, INTERVAL 12 DAY), '17:00', '20:00', 3.0, 'Payroll adjustments.',                     'Rejected', 4,    DATE_SUB(@mon, INTERVAL 11 DAY), 'Adjustments can wait until the next cut-off.');

-- ---------------------------------------------------------------------
-- Undertime requests (regular shift ends at 17:00)
-- ---------------------------------------------------------------------
INSERT INTO undertime_requests (employee_id, ut_date, requested_time_out, hours, reason, status, processed_by_user_id, processed_at, remarks) VALUES
 (4,  DATE_SUB(@mon, INTERVAL 9 DAY),  '15:00', 2.00, 'Medical check-up appointment.',          'Approved', 2,    DATE_SUB(@mon, INTERVAL 10 DAY), NULL),
 (4,  DATE_ADD(@mon, INTERVAL 1 DAY),  '16:00', 1.00, 'Pick up child from school.',             'Pending',  NULL, NULL, NULL),
 (5,  DATE_SUB(@mon, INTERVAL 13 DAY), '14:00', 3.00, 'Processing of government ID.',           'Pending',  NULL, NULL, NULL),
 (6,  DATE_SUB(@mon, INTERVAL 17 DAY), '13:00', 4.00, 'Personal matter.',                       'Rejected', 4,    DATE_SUB(@mon, INTERVAL 18 DAY), 'Audit visit is scheduled that afternoon.'),
 (7,  DATE_SUB(@mon, INTERVAL 18 DAY), '16:30', 0.50, 'Bank transaction before closing time.',  'Approved', 3,    DATE_SUB(@mon, INTERVAL 18 DAY), NULL),
 (11, DATE_SUB(@mon, INTERVAL 4 DAY),  '15:30', 1.50, 'Parent-teacher conference.',             'Pending',  NULL, NULL, NULL),
 (8,  DATE_SUB(@mon, INTERVAL 19 DAY), '15:00', 2.00, 'Personal errand.',                       'Rejected', 2,    DATE_SUB(@mon, INTERVAL 20 DAY), 'Scheduled network maintenance.');

-- ---------------------------------------------------------------------
-- Filing dates: a few days before the request date (never in the future,
-- and never after the request was processed).
-- ---------------------------------------------------------------------
UPDATE leave_requests     SET created_at = LEAST(DATE_SUB(start_date, INTERVAL 7 DAY), COALESCE(DATE_SUB(processed_at, INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)), DATE_SUB(NOW(), INTERVAL 1 DAY));
UPDATE overtime_requests  SET created_at = LEAST(DATE_ADD(ot_date, INTERVAL 1 DAY),    COALESCE(DATE_SUB(processed_at, INTERVAL 2 HOUR), DATE_SUB(NOW(), INTERVAL 1 DAY)), DATE_SUB(NOW(), INTERVAL 1 DAY));
UPDATE undertime_requests SET created_at = LEAST(DATE_SUB(ut_date, INTERVAL 2 DAY),    COALESCE(DATE_SUB(processed_at, INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)), DATE_SUB(NOW(), INTERVAL 1 DAY));
UPDATE leave_requests SET updated_at = COALESCE(processed_at, created_at);
UPDATE overtime_requests SET updated_at = COALESCE(processed_at, created_at);
UPDATE undertime_requests SET updated_at = COALESCE(processed_at, created_at);

-- ---------------------------------------------------------------------
-- Request logs (history). Every request has a "Submitted" row by its owner,
-- and processed requests have an "Approved"/"Rejected"/"Cancelled" row.
-- ---------------------------------------------------------------------
INSERT INTO request_logs (request_kind, request_id, action, from_status, to_status, acted_by_user_id, remarks, acted_at)
SELECT 'Leave', r.id, 'Submitted', NULL, 'Pending', u.id, NULL, r.created_at
FROM leave_requests r JOIN users u ON u.employee_id = r.employee_id
UNION ALL
SELECT 'Overtime', r.id, 'Submitted', NULL, 'Pending', u.id, NULL, r.created_at
FROM overtime_requests r JOIN users u ON u.employee_id = r.employee_id
UNION ALL
SELECT 'Undertime', r.id, 'Submitted', NULL, 'Pending', u.id, NULL, r.created_at
FROM undertime_requests r JOIN users u ON u.employee_id = r.employee_id;

INSERT INTO request_logs (request_kind, request_id, action, from_status, to_status, acted_by_user_id, remarks, acted_at)
SELECT 'Leave', id, status, 'Pending', status, processed_by_user_id, remarks, processed_at
FROM leave_requests WHERE status IN ('Approved','Rejected')
UNION ALL
SELECT 'Overtime', id, status, 'Pending', status, processed_by_user_id, remarks, processed_at
FROM overtime_requests WHERE status IN ('Approved','Rejected')
UNION ALL
SELECT 'Undertime', id, status, 'Pending', status, processed_by_user_id, remarks, processed_at
FROM undertime_requests WHERE status IN ('Approved','Rejected');

-- Cancelled requests: the owner cancelled them.
INSERT INTO request_logs (request_kind, request_id, action, from_status, to_status, acted_by_user_id, remarks, acted_at)
SELECT 'Leave', r.id, 'Cancelled', 'Pending', 'Cancelled', u.id, 'Cancelled by employee', DATE_SUB(r.start_date, INTERVAL 3 DAY)
FROM leave_requests r JOIN users u ON u.employee_id = r.employee_id
WHERE r.status = 'Cancelled';

-- Cancelled requests were processed by their owner.
UPDATE leave_requests r JOIN users u ON u.employee_id = r.employee_id
SET r.processed_by_user_id = u.id, r.processed_at = DATE_SUB(r.start_date, INTERVAL 3 DAY)
WHERE r.status = 'Cancelled';
