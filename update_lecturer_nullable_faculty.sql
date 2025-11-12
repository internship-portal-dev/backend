-- Script ?? update b?ng lecturer - cho phép id_faculty nullable
-- Ch?y script này trong PostgreSQL

-- B??c 1: Alter column ?? cho phép NULL
ALTER TABLE lecturer 
ALTER COLUMN id_faculty DROP NOT NULL;

-- B??c 2: Verify
SELECT 
    column_name, 
    data_type, 
    is_nullable 
FROM information_schema.columns 
WHERE table_name = 'lecturer' 
    AND column_name = 'id_faculty';

-- Expected result: is_nullable = 'YES'
