-- =====================================================================
-- ELOMS - Employee Leave and Overtime Management System
-- 01_create_database.sql : creates the database, all tables, keys and indexes.
-- Run this first in MySQL Workbench (MySQL 8.0.16+), then 02_seed_data.sql.
-- Keep in sync with src/ELOMS.Web/Data/AppDbContext.cs
-- =====================================================================

DROP DATABASE IF EXISTS eloms_db;
CREATE DATABASE eloms_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE eloms_db;

-- ---------------------------------------------------------------------
-- departments
-- ---------------------------------------------------------------------
CREATE TABLE departments (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    name         VARCHAR(100) NOT NULL,
    description  VARCHAR(255) NULL,
    created_at   DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at   DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT uq_departments_name UNIQUE (name)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- employees (manager_id points to another employee)
-- ---------------------------------------------------------------------
CREATE TABLE employees (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    employee_no      VARCHAR(20)  NOT NULL,
    first_name       VARCHAR(50)  NOT NULL,
    last_name        VARCHAR(50)  NOT NULL,
    email            VARCHAR(100) NOT NULL,
    contact_no       VARCHAR(20)  NULL,
    position         VARCHAR(100) NOT NULL,
    employment_type  VARCHAR(20)  NOT NULL DEFAULT 'Regular',
    date_hired       DATE         NOT NULL,
    department_id    INT          NOT NULL,
    manager_id       INT          NULL,
    is_active        TINYINT(1)   NOT NULL DEFAULT 1,
    created_at       DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at       DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT uq_employees_employee_no UNIQUE (employee_no),
    CONSTRAINT uq_employees_email UNIQUE (email),
    CONSTRAINT ck_employees_employment_type CHECK (employment_type IN ('Regular','Probationary','Contractual')),
    CONSTRAINT fk_employees_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE RESTRICT,
    CONSTRAINT fk_employees_manager    FOREIGN KEY (manager_id)    REFERENCES employees(id)   ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE INDEX ix_employees_department_id ON employees(department_id);
CREATE INDEX ix_employees_manager_id    ON employees(manager_id);

-- ---------------------------------------------------------------------
-- users (login accounts; Admin has no employee record)
-- ---------------------------------------------------------------------
CREATE TABLE users (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    username       VARCHAR(50)  NOT NULL,
    password_hash  VARCHAR(255) NOT NULL,
    role           VARCHAR(20)  NOT NULL DEFAULT 'Employee',
    employee_id    INT          NULL,
    is_active      TINYINT(1)   NOT NULL DEFAULT 1,
    last_login_at  DATETIME(6)  NULL,
    created_at     DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at     DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT uq_users_username UNIQUE (username),
    CONSTRAINT uq_users_employee_id UNIQUE (employee_id),
    CONSTRAINT ck_users_role CHECK (role IN ('Admin','Manager','Employee')),
    CONSTRAINT fk_users_employee FOREIGN KEY (employee_id) REFERENCES employees(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- leave_types
-- ---------------------------------------------------------------------
CREATE TABLE leave_types (
    id                     INT AUTO_INCREMENT PRIMARY KEY,
    name                   VARCHAR(50)  NOT NULL,
    default_days_per_year  DECIMAL(5,1) NOT NULL DEFAULT 0,
    is_paid                TINYINT(1)   NOT NULL DEFAULT 1,
    requires_attachment    TINYINT(1)   NOT NULL DEFAULT 0,
    created_at             DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at             DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT uq_leave_types_name UNIQUE (name)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- leave_balances (one row per employee, leave type and year)
-- ---------------------------------------------------------------------
CREATE TABLE leave_balances (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    employee_id     INT          NOT NULL,
    leave_type_id   INT          NOT NULL,
    year            INT          NOT NULL,
    allocated_days  DECIMAL(5,1) NOT NULL DEFAULT 0,
    used_days       DECIMAL(5,1) NOT NULL DEFAULT 0,
    created_at      DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at      DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT uq_leave_balances_emp_type_year UNIQUE (employee_id, leave_type_id, year),
    CONSTRAINT ck_leave_balances_days CHECK (allocated_days >= 0 AND used_days >= 0),
    CONSTRAINT fk_leave_balances_employee   FOREIGN KEY (employee_id)   REFERENCES employees(id)   ON DELETE CASCADE,
    CONSTRAINT fk_leave_balances_leave_type FOREIGN KEY (leave_type_id) REFERENCES leave_types(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE INDEX ix_leave_balances_leave_type_id ON leave_balances(leave_type_id);

-- ---------------------------------------------------------------------
-- leave_requests
-- ---------------------------------------------------------------------
CREATE TABLE leave_requests (
    id                    INT AUTO_INCREMENT PRIMARY KEY,
    employee_id           INT          NOT NULL,
    leave_type_id         INT          NOT NULL,
    start_date            DATE         NOT NULL,
    end_date              DATE         NOT NULL,
    total_days            DECIMAL(5,1) NOT NULL,
    reason                VARCHAR(500) NOT NULL,
    status                VARCHAR(20)  NOT NULL DEFAULT 'Pending',
    processed_by_user_id  INT          NULL,
    processed_at          DATETIME(6)  NULL,
    remarks               VARCHAR(500) NULL,
    created_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT ck_leave_requests_status CHECK (status IN ('Pending','Approved','Rejected','Cancelled')),
    CONSTRAINT ck_leave_requests_dates  CHECK (end_date >= start_date),
    CONSTRAINT fk_leave_requests_employee     FOREIGN KEY (employee_id)          REFERENCES employees(id)   ON DELETE RESTRICT,
    CONSTRAINT fk_leave_requests_leave_type   FOREIGN KEY (leave_type_id)        REFERENCES leave_types(id) ON DELETE RESTRICT,
    CONSTRAINT fk_leave_requests_processed_by FOREIGN KEY (processed_by_user_id) REFERENCES users(id)       ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE INDEX ix_leave_requests_employee_id ON leave_requests(employee_id);
CREATE INDEX ix_leave_requests_leave_type_id ON leave_requests(leave_type_id);
CREATE INDEX ix_leave_requests_processed_by ON leave_requests(processed_by_user_id);
CREATE INDEX ix_leave_requests_status ON leave_requests(status);

-- ---------------------------------------------------------------------
-- overtime_requests
-- ---------------------------------------------------------------------
CREATE TABLE overtime_requests (
    id                    INT AUTO_INCREMENT PRIMARY KEY,
    employee_id           INT          NOT NULL,
    ot_date               DATE         NOT NULL,
    start_time            TIME         NOT NULL,
    end_time              TIME         NOT NULL,
    hours                 DECIMAL(4,1) NOT NULL,
    reason                VARCHAR(500) NOT NULL,
    status                VARCHAR(20)  NOT NULL DEFAULT 'Pending',
    processed_by_user_id  INT          NULL,
    processed_at          DATETIME(6)  NULL,
    remarks               VARCHAR(500) NULL,
    created_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT ck_overtime_requests_status CHECK (status IN ('Pending','Approved','Rejected','Cancelled')),
    CONSTRAINT ck_overtime_requests_hours  CHECK (hours BETWEEN 0.5 AND 8.0),
    CONSTRAINT ck_overtime_requests_times  CHECK (end_time > start_time),
    CONSTRAINT fk_overtime_requests_employee     FOREIGN KEY (employee_id)          REFERENCES employees(id) ON DELETE RESTRICT,
    CONSTRAINT fk_overtime_requests_processed_by FOREIGN KEY (processed_by_user_id) REFERENCES users(id)     ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE INDEX ix_overtime_requests_employee_id ON overtime_requests(employee_id);
CREATE INDEX ix_overtime_requests_processed_by ON overtime_requests(processed_by_user_id);
CREATE INDEX ix_overtime_requests_status ON overtime_requests(status);

-- ---------------------------------------------------------------------
-- undertime_requests (hours = 17:00 shift end - requested_time_out)
-- ---------------------------------------------------------------------
CREATE TABLE undertime_requests (
    id                    INT AUTO_INCREMENT PRIMARY KEY,
    employee_id           INT          NOT NULL,
    ut_date               DATE         NOT NULL,
    requested_time_out    TIME         NOT NULL,
    hours                 DECIMAL(4,2) NOT NULL,
    reason                VARCHAR(500) NOT NULL,
    status                VARCHAR(20)  NOT NULL DEFAULT 'Pending',
    processed_by_user_id  INT          NULL,
    processed_at          DATETIME(6)  NULL,
    remarks               VARCHAR(500) NULL,
    created_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at            DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT ck_undertime_requests_status CHECK (status IN ('Pending','Approved','Rejected','Cancelled')),
    CONSTRAINT ck_undertime_requests_hours  CHECK (hours BETWEEN 0.5 AND 4.0),
    CONSTRAINT fk_undertime_requests_employee     FOREIGN KEY (employee_id)          REFERENCES employees(id) ON DELETE RESTRICT,
    CONSTRAINT fk_undertime_requests_processed_by FOREIGN KEY (processed_by_user_id) REFERENCES users(id)     ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE INDEX ix_undertime_requests_employee_id ON undertime_requests(employee_id);
CREATE INDEX ix_undertime_requests_processed_by ON undertime_requests(processed_by_user_id);
CREATE INDEX ix_undertime_requests_status ON undertime_requests(status);

-- ---------------------------------------------------------------------
-- request_logs (history: one row per status change of any request)
-- ---------------------------------------------------------------------
CREATE TABLE request_logs (
    id                INT AUTO_INCREMENT PRIMARY KEY,
    request_kind      VARCHAR(20)  NOT NULL,
    request_id        INT          NOT NULL,
    action            VARCHAR(20)  NOT NULL,
    from_status       VARCHAR(20)  NULL,
    to_status         VARCHAR(20)  NOT NULL,
    acted_by_user_id  INT          NOT NULL,
    remarks           VARCHAR(500) NULL,
    acted_at          DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CONSTRAINT ck_request_logs_kind   CHECK (request_kind IN ('Leave','Overtime','Undertime')),
    CONSTRAINT ck_request_logs_action CHECK (action IN ('Submitted','Approved','Rejected','Cancelled','Edited')),
    CONSTRAINT ck_request_logs_from   CHECK (from_status IS NULL OR from_status IN ('Pending','Approved','Rejected','Cancelled')),
    CONSTRAINT ck_request_logs_to     CHECK (to_status IN ('Pending','Approved','Rejected','Cancelled')),
    CONSTRAINT fk_request_logs_acted_by FOREIGN KEY (acted_by_user_id) REFERENCES users(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE INDEX ix_request_logs_kind_request ON request_logs(request_kind, request_id);
CREATE INDEX ix_request_logs_acted_by ON request_logs(acted_by_user_id);
