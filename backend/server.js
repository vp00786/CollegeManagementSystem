/*
================================================
Node.js Backend Server for College Management
(Full CRUD + Login & Role-Based Access)
(Includes sp_GetStudentDetails endpoint)
================================================
*/
import express from 'express';
import sql from 'mssql';
import cors from 'cors';

// Initialize Express App
const app = express();
const port = 3000;

// Middleware
app.use(cors()); 
app.use(express.json()); 

// --- DATABASE CONFIGURATION ---
const dbConfig = {
    user: 'sa',
    password: 'Nirved@123', // Your confirmed password
    server: 'localhost', // Use 'localhost' for default instance
    database: 'CollegeDB',
    options: {
        encrypt: false, 
        trustServerCertificate: true // For local development
    }
};

// Global connection pool
let pool;
try {
    pool = await sql.connect(dbConfig);
    console.log("Connected to SQL Server database successfully!");
} catch (err) {
    console.error("!!! DATABASE CONNECTION FAILED !!!");
    console.error(err.message);
    console.error("Please check your dbConfig in server.js");
}

// --- Helper for safe deletion ---
async function safeDelete(req, res, table, idField, id) {
    try {
        const request = pool.request();
        request.input(idField, sql.Int, id);
        
        const result = await request.query(`DELETE FROM ${table} WHERE ${idField} = @${idField}`);

        if (result.rowsAffected[0] > 0) {
            console.log(`Deleted ${table} with ID: ${id}`);
            res.status(200).json({ message: `${table} deleted successfully` });
        } else {
            console.log(`${table} with ID ${id} not found for deletion.`);
            res.status(404).json({ message: `${table} not found` });
        }
    } catch (err) {
        console.error(`Error deleting ${table} ${id}:`, err.message);
        if (err.number === 547) { // Foreign key constraint error
            return res.status(400).json({ message: `Cannot delete ${table}. It is still referenced by other records.`, error: err.message });
        }
        res.status(500).json({ message: `Error deleting ${table}`, error: err.message });
    }
}


// ===================================
// --- NEW SECURITY ENDPOINTS ---
// ===================================

app.post('/api/login', async (req, res) => {
    const { role, id, password } = req.body;

    if (!role || !id || !password) {
        return res.status(400).json({ message: 'Role, ID, and Password are required.' });
    }

    let tableName;
    let idFieldName;

    if (role === 'student') {
        tableName = 'Student';
        idFieldName = 'StudentID';
    } else if (role === 'faculty') {
        tableName = 'Faculty';
        idFieldName = 'FacultyID';
    } else {
        return res.status(400).json({ message: 'Invalid role specified.' });
    }

    try {
        const request = pool.request();
        request.input('ID', sql.Int, id);
        
        const result = await request.query(`SELECT Password, FirstName FROM ${tableName} WHERE ${idFieldName} = @ID`);

        if (result.recordset.length === 0) {
            // User ID not found
            return res.status(401).json({ message: 'Invalid ID or Password.' });
        }

        const user = result.recordset[0];
        
        if (user.Password === password) {
            // SUCCESS!
            console.log(`Login successful for ${role}: ${user.FirstName} (ID: ${id})`);
            res.status(200).json({
                message: 'Login successful!',
                role: role,
                id: id,
                name: user.FirstName
            });
        } else {
            // Password incorrect
            console.warn(`Failed login attempt for ID: ${id}`);
            return res.status(401).json({ message: 'Invalid ID or Password.' });
        }
    } catch (err) {
        console.error('Login error:', err.message);
        res.status(500).json({ message: 'Server error during login', error: err.message });
    }
});

// New endpoint for students to get ONLY their own grades
app.get('/api/my-grades/:studentId', async (req, res) => {
    const { studentId } = req.params;
    if (!studentId) {
        return res.status(400).json({ message: 'Student ID is required.' });
    }

    try {
        const request = pool.request();
        request.input('StudentID', sql.Int, studentId);
        
        // Query the VIEW for this specific student
        const result = await request.query('SELECT * FROM v_StudentGrades WHERE StudentID = @StudentID');
        
        res.json(result.recordset);
    } catch (err) {
        console.error(`Error fetching grades for student ${studentId}:`, err.message);
        res.status(500).json({ message: 'Error fetching grades', error: err.message });
    }
});


// ===================================
// --- ADMIN / FACULTY ENDPOINTS ---
// ===================================

// === STUDENT ENDPOINTS ===

// --- NEW ENDPOINT TO CALL STORED PROCEDURE ---
app.get('/api/student-details/:id', async (req, res) => {
    const { id } = req.params;
    if (!id) {
        return res.status(400).json({ message: 'Student ID is required.' });
    }

    try {
        const request = pool.request();
        request.input('StudentID', sql.Int, id);
        
        // Execute the stored procedure
        const result = await request.execute('sp_GetStudentDetails');
        
        if (result.recordset.length === 0) {
            return res.status(404).json({ message: 'Student details not found.' });
        }
        
        res.json(result.recordset[0]); // Return the first (and only) result
    } catch (err) {
        console.error(`Error fetching details for student ${id}:`, err.message);
        res.status(500).json({ message: 'Error fetching student details', error: err.message });
    }
});


app.get('/api/students', async (req, res) => {
    try {
        // Don't send password to frontend
        const result = await pool.request().query('SELECT StudentID, FirstName, LastName, Email, PhoneNumber, EnrollmentDate, CourseID, DepartmentID FROM Student');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching students', error: err.message });
    }
});

app.post('/api/students', async (req, res) => {
    const { FirstName, LastName, Email, PhoneNumber, EnrollmentDate, CourseID, DepartmentID, Password } = req.body;
    if (!FirstName || !LastName || !Email || !DepartmentID || !CourseID || !EnrollmentDate || !Password) {
        return res.status(400).json({ message: 'All fields including Password are required.' });
    }
    try {
        const request = pool.request();
        request.input('FirstName', sql.NVarChar, FirstName);
        request.input('LastName', sql.NVarChar, LastName);
        request.input('Email', sql.NVarChar, Email);
        request.input('PhoneNumber', sql.NVarChar, PhoneNumber);
        request.input('EnrollmentDate', sql.Date, EnrollmentDate);
        request.input('CourseID', sql.Int, CourseID);
        request.input('DepartmentID', sql.Int, DepartmentID);
        request.input('Password', sql.NVarChar, Password); // Add password

        const result = await request.query(
            'INSERT INTO Student (FirstName, LastName, Email, PhoneNumber, EnrollmentDate, CourseID, DepartmentID, [Password]) OUTPUT inserted.StudentID VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @EnrollmentDate, @CourseID, @DepartmentID, @Password)'
        );
        res.status(201).json({ 
            message: 'Student registered successfully', 
            newStudentId: result.recordset[0].StudentID
        });
    } catch (err) {
        res.status(500).json({ message: 'Error registering student', error: err.message });
    }
});

app.delete('/api/students/:id', async (req, res) => {
    const { id } = req.params;
    if (!id) return res.status(400).json({ message: 'Student ID is required.' });

    try {
        const request = pool.request();
        request.input('StudentID', sql.Int, id);
        
        // Delete dependencies first
        await request.query('DELETE FROM ExamResult WHERE StudentID = @StudentID');
        await request.query('DELETE FROM StudentEnrollment WHERE StudentID = @StudentID');
        
        // Note: The trigger 'trg_StudentDelete' will fire AFTER this next delete
        const result = await request.query('DELETE FROM Student WHERE StudentID = @StudentID');

        if (result.rowsAffected[0] > 0) {
            console.log(`Deleted student with ID: ${id}`);
            res.status(200).json({ message: 'Student deleted successfully' });
        } else {
            res.status(404).json({ message: 'Student not found' });
        }
    } catch (err) {
        console.error(`Error deleting student ${id}:`, err.message);
        res.status(500).json({ message: 'Error deleting student', error: err.message });
    }
});

// === FACULTY ENDPOINTS ===
app.get('/api/faculty', async (req, res) => {
    try {
        // We remove the password from being sent to the frontend
        const result = await pool.request().query('SELECT FacultyID, FirstName, LastName, Email, PhoneNumber, HireDate, DepartmentID FROM Faculty');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching faculty', error: err.message });
    }
});

app.put('/api/faculty/:id', async (req, res) => {
    const { id } = req.params;
    const { FirstName, LastName, Email, PhoneNumber, HireDate, DepartmentID, Password } = req.body;
    if (!id || !FirstName || !LastName || !Email || !DepartmentID || !HireDate) {
        return res.status(400).json({ message: 'ID, FirstName, LastName, Email, HireDate, and DeptID are required.' });
    }
    try {
        const request = pool.request();
        request.input('FacultyID', sql.Int, id);
        request.input('FirstName', sql.NVarChar, FirstName);
        request.input('LastName', sql.NVarChar, LastName);
        request.input('Email', sql.NVarChar, Email);
        request.input('PhoneNumber', sql.NVarChar, PhoneNumber);
        request.input('HireDate', sql.Date, HireDate);
        request.input('DepartmentID', sql.Int, DepartmentID);

        let query = `UPDATE Faculty SET 
                     FirstName = @FirstName, 
                     LastName = @LastName, 
                     Email = @Email, 
                     PhoneNumber = @PhoneNumber, 
                     HireDate = @HireDate, 
                     DepartmentID = @DepartmentID 
                     WHERE FacultyID = @FacultyID`;
        
        // Only update password if one was provided
        if (Password && Password.length > 0) {
             query = `UPDATE Faculty SET 
                     FirstName = @FirstName, 
                     LastName = @LastName, 
                     Email = @Email, 
                     PhoneNumber = @PhoneNumber, 
                     HireDate = @HireDate, 
                     DepartmentID = @DepartmentID,
                     [Password] = @Password 
                     WHERE FacultyID = @FacultyID`;
            request.input('Password', sql.NVarChar, Password);
        }

        const result = await request.query(query);
        if (result.rowsAffected[0] > 0) {
            res.status(200).json({ message: 'Faculty updated successfully' });
        } else {
            res.status(404).json({ message: 'Faculty not found' });
        }
    } catch (err) {
        res.status(500).json({ message: 'Error updating faculty', error: err.message });
    }
});

// === COURSE ENDPOINTS ===
app.get('/api/courses', async (req, res) => {
    try {
        const result = await pool.request().query('SELECT * FROM Course');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching courses', error: err.message });
    }
});

app.put('/api/courses/:id', async (req, res) => {
    const { id } = req.params;
    const { CourseName, Credits, DepartmentID } = req.body;
    if (!id || !CourseName || !Credits || !DepartmentID) {
        return res.status(400).json({ message: 'ID, CourseName, Credits, and DeptID are required.' });
    }
    try {
        const request = pool.request();
        request.input('CourseID', sql.Int, id);
        request.input('CourseName', sql.NVarChar, CourseName);
        request.input('Credits', sql.Int, Credits);
        request.input('DepartmentID', sql.Int, DepartmentID);

        const result = await request.query(
            `UPDATE Course 
             SET CourseName = @CourseName, Credits = @Credits, DepartmentID = @DepartmentID 
             WHERE CourseID = @CourseID`
        );
        if (result.rowsAffected[0] > 0) {
            res.status(200).json({ message: 'Course updated successfully' });
        } else {
            res.status(404).json({ message: 'Course not found' });
        }
    } catch (err) {
        res.status(500).json({ message: 'Error updating course', error: err.message });
    }
});


// === DEPARTMENT ENDPOINTS (Full CRUD) ===
app.get('/api/departments', async (req, res) => {
    try {
        const result = await pool.request().query('SELECT * FROM Department');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching departments', error: err.message });
    }
});

app.post('/api/departments', async (req, res) => {
    const { DepartmentName } = req.body; 
    if (!DepartmentName) {
        return res.status(400).json({ message: 'DepartmentName is required.' });
    }
    try {
        const request = pool.request();
        request.input('DepartmentName', sql.NVarChar, DepartmentName);
        await request.query('INSERT INTO Department (DepartmentName) VALUES (@DepartmentName)');
        res.status(201).json({ message: 'Department created successfully' });
    } catch (err) {
        res.status(500).json({ message: 'Error creating department', error: err.message });
    }
});

app.put('/api/departments/:id', async (req, res) => {
    const { id } = req.params;
    const { DepartmentName } = req.body; 
    if (!id || !DepartmentName) {
        return res.status(400).json({ message: 'ID and DepartmentName are required.' });
    }
    try {
        const request = pool.request();
        request.input('DeptID', sql.Int, id);
        request.input('DepartmentName', sql.NVarChar, DepartmentName);
        const result = await request.query(
            'UPDATE Department SET DepartmentName = @DepartmentName WHERE DepartmentID = @DeptID'
        );
        if (result.rowsAffected[0] > 0) {
            res.status(200).json({ message: 'Department updated successfully' });
        } else {
            res.status(404).json({ message: 'Department not found' });
        }
    } catch (err) {
        res.status(500).json({ message: 'Error updating department', error: err.message });
    }
});

app.delete('/api/departments/:id', (req, res) => {
    safeDelete(req, res, 'Department', 'DepartmentID', req.params.id);
});


// === SUBJECT ENDPOINTS (Full CRUD) ===
app.get('/api/subjects', async (req, res) => {
    try {
        const result = await pool.request().query('SELECT * FROM Subject');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching subjects', error: err.message });
    }
});

app.post('/api/subjects', async (req, res) => {
    const { SubjectName, SubjectCode, CourseID, FacultyID } = req.body;
    if (!SubjectName || !SubjectCode || !CourseID || !FacultyID) {
        return res.status(400).json({ message: 'SubjectName, SubjectCode, CourseID, and FacultyID are required.' });
    }
    try {
        const request = pool.request();
        request.input('SubjectName', sql.NVarChar, SubjectName);
        request.input('SubjectCode', sql.NVarChar, SubjectCode);
        request.input('CourseID', sql.Int, CourseID);
        request.input('FacultyID', sql.Int, FacultyID);
        await request.query('INSERT INTO Subject (SubjectName, SubjectCode, CourseID, FacultyID) VALUES (@SubjectName, @SubjectCode, @CourseID, @FacultyID)');
        res.status(201).json({ message: 'Subject created successfully' });
    } catch (err) {
        res.status(500).json({ message: 'Error creating subject', error: err.message });
    }
});

app.put('/api/subjects/:id', async (req, res) => {
    const { id } = req.params;
    const { SubjectName, SubjectCode, CourseID, FacultyID } = req.body;
    if (!id || !SubjectName || !SubjectCode || !CourseID || !FacultyID) {
        return res.status(400).json({ message: 'ID, SubjectName, SubjectCode, CourseID, and FacultyID are required.' });
    }
    try {
        const request = pool.request();
        request.input('SubjectID', sql.Int, id);
        request.input('SubjectName', sql.NVarChar, SubjectName);
        request.input('SubjectCode', sql.NVarChar, SubjectCode);
        request.input('CourseID', sql.Int, CourseID);
        request.input('FacultyID', sql.Int, FacultyID);
        const result = await request.query(
            'UPDATE Subject SET SubjectName = @SubjectName, SubjectCode = @SubjectCode, CourseID = @CourseID, FacultyID = @FacultyID WHERE SubjectID = @SubjectID'
        );
        if (result.rowsAffected[0] > 0) {
            res.status(200).json({ message: 'Subject updated successfully' });
        } else {
            res.status(404).json({ message: 'Subject not found' });
        }
    } catch (err) {
        res.status(500).json({ message: 'Error updating subject', error: err.message });
    }
});

app.delete('/api/subjects/:id', (req, res) => {
    safeDelete(req, res, 'Subject', 'SubjectID', req.params.id);
});


// === EXAM (RESULT) ENDPOINTS (Full CRUD) ===
app.get('/api/examresults', async (req, res) => { 
    try {
        const query = `
            SELECT 
                er.ResultID, 
                er.StudentID,
                s.FirstName + ' ' + s.LastName AS StudentName,
                e.ExamID,
                e.ExamName,
                sub.SubjectName,
                e.MaxMarks,
                er.MarksObtained, 
                e.ExamDate
            FROM ExamResult er
            JOIN Student s ON er.StudentID = s.StudentID
            JOIN Exam e ON er.ExamID = e.ExamID
            JOIN Subject sub ON e.SubjectID = sub.SubjectID
        `;
        const result = await pool.request().query(query);
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching exam results', error: err.message });
    }
});

app.post('/api/examresults', async (req, res) => {
    const { StudentID, ExamID, MarksObtained } = req.body;
    if (!StudentID || !ExamID || MarksObtained === undefined) {
        return res.status(400).json({ message: 'StudentID, ExamID, and MarksObtained are required.' });
    }
    try {
        const request = pool.request();
        request.input('StudentID', sql.Int, StudentID);
        request.input('ExamID', sql.Int, ExamID);
        request.input('MarksObtained', sql.Int, MarksObtained);
        await request.query('INSERT INTO ExamResult (StudentID, ExamID, MarksObtained) VALUES (@StudentID, @ExamID, @MarksObtained)');
        res.status(201).json({ message: 'Exam result created successfully' });
    } catch (err) {
        res.status(500).json({ message: 'Error creating exam result', error: err.message });
    }
});

app.put('/api/examresults/:id', async (req, res) => {
    const { id } = req.params; // This is ResultID
    const { StudentID, ExamID, MarksObtained } = req.body;
    if (!id || !StudentID || !ExamID || MarksObtained === undefined) {
        return res.status(400).json({ message: 'ResultID, StudentID, ExamID, and MarksObtained are required.' });
    }
    try {
        const request = pool.request();
        request.input('ResultID', sql.Int, id);
        request.input('StudentID', sql.Int, StudentID);
        request.input('ExamID', sql.Int, ExamID);
        request.input('MarksObtained', sql.Int, MarksObtained);
        const result = await request.query(
            'UPDATE ExamResult SET StudentID = @StudentID, ExamID = @ExamID, MarksObtained = @MarksObtained WHERE ResultID = @ResultID'
        );
        if (result.rowsAffected[0] > 0) {
            res.status(200).json({ message: 'Exam result updated successfully' });
        } else {
            res.status(404).json({ message: 'Exam result not found' });
        }
    } catch (err) {
        res.status(500).json({ message: 'Error updating exam result', error: err.message });
    }
});

app.delete('/api/examresults/:id', (req, res) => {
    safeDelete(req, res, 'ExamResult', 'ResultID', req.params.id);
});

// We also need endpoints for the Exam table itself
app.get('/api/examslist', async (req, res) => {
    try {
        const result = await pool.request().query('SELECT e.*, s.SubjectName FROM Exam e JOIN Subject s ON e.SubjectID = s.SubjectID');
        res.json(result.recordset);
    } catch (err) {
        res.status(500).json({ message: 'Error fetching exams list', error: err.message });
    }
});

app.post('/api/examslist', async (req, res) => {
    const { ExamName, SubjectID, ExamDate, MaxMarks } = req.body;
    if (!ExamName || !SubjectID || !ExamDate || !MaxMarks) {
        return res.status(400).json({ message: 'All fields are required' });
    }
    try {
        const request = pool.request();
        request.input('ExamName', sql.NVarChar, ExamName);
        request.input('SubjectID', sql.Int, SubjectID);
        request.input('ExamDate', sql.Date, ExamDate);
        request.input('MaxMarks', sql.Int, MaxMarks);
        await request.query('INSERT INTO Exam (ExamName, SubjectID, ExamDate, MaxMarks) VALUES (@ExamName, @SubjectID, @ExamDate, @MaxMarks)');
        res.status(201).json({ message: 'Exam created successfully' });
    } catch (err) {
        res.status(500).json({ message: 'Error creating exam', error: err.message });
    }
});


// Start the server
app.listen(port, () => {
    console.log(`Server running at http://localhost:${port}`);
});