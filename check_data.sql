-- Script ?? ki?m tra data integrity
-- Ch?y script này trong PostgreSQL ?? debug

-- 1. Ki?m tra application_form có data không
SELECT 
    af.id,
    af.student_code,
    af.full_name,
    af.status,
    af.id_faculty,
    af.id_department,
    af.id_position
FROM application_form af
WHERE af.status = 'pending'
LIMIT 10;

-- 2. Ki?m tra foreign keys có h?p l? không
SELECT 
    af.id,
    af.student_code,
    af.full_name,
    af.id_faculty,
    f.name as faculty_name,
    af.id_department,
    d.name as department_name,
    af.id_position,
    p.name as position_name
FROM application_form af
LEFT JOIN faculty f ON af.id_faculty = f.id
LEFT JOIN department d ON af.id_department = d.id
LEFT JOIN position p ON af.id_position = p.id
WHERE af.status = 'pending'
LIMIT 10;

-- 3. Ki?m tra có records nào b? NULL không
SELECT 
    COUNT(*) as total_pending,
    COUNT(f.id) as has_faculty,
    COUNT(d.id) as has_department,
    COUNT(p.id) as has_position
FROM application_form af
LEFT JOIN faculty f ON af.id_faculty = f.id
LEFT JOIN department d ON af.id_department = d.id
LEFT JOIN position p ON af.id_position = p.id
WHERE af.status = 'pending';

-- 4. Tìm records b? broken foreign keys
SELECT 
    af.id,
    af.student_code,
    CASE WHEN f.id IS NULL THEN 'Missing Faculty' ELSE 'OK' END as faculty_status,
    CASE WHEN d.id IS NULL THEN 'Missing Department' ELSE 'OK' END as department_status,
    CASE WHEN p.id IS NULL THEN 'Missing Position' ELSE 'OK' END as position_status
FROM application_form af
LEFT JOIN faculty f ON af.id_faculty = f.id
LEFT JOIN department d ON af.id_department = d.id
LEFT JOIN position p ON af.id_position = p.id
WHERE af.status = 'pending'
    AND (f.id IS NULL OR d.id IS NULL OR p.id IS NULL);

-- 5. Ki?m tra v?i faculty/department ID c? th? (thay s? 1 b?ng ID t? token)
SELECT 
    af.id,
    af.student_code,
    af.full_name,
    f.name as faculty_name,
    d.name as department_name,
    p.name as position_name
FROM application_form af
LEFT JOIN faculty f ON af.id_faculty = f.id
LEFT JOIN department d ON af.id_department = d.id
LEFT JOIN position p ON af.id_position = p.id
WHERE af.status = 'pending'
    AND af.id_faculty = 1  -- Thay b?ng faculty ID t? JWT token
LIMIT 10;

SELECT 
    af.id,
    af.student_code,
    af.full_name,
    f.name as faculty_name,
    d.name as department_name,
    p.name as position_name
FROM application_form af
LEFT JOIN faculty f ON af.id_faculty = f.id
LEFT JOIN department d ON af.id_department = d.id
LEFT JOIN position p ON af.id_position = p.id
WHERE af.status = 'pending'
    AND af.id_department = 1  -- Thay b?ng department ID t? JWT token
LIMIT 10;
