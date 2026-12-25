IF NOT EXISTS (SELECT 1 FROM subjects)
BEGIN
INSERT INTO subjects (Name, Grade, Duration) VALUES
(N'Math', 1, 1.5), (N'Science', 1, 1), (N'English', 2, 1), (N'Computer', 3, 2);
INSERT INTO teacher (Name, Email, Specialization) VALUES
(N'Youssef Elalfy', N'youssefelalfiy1@gmail.com', N'Computer Science'),
(N'Test Teacher 1', N'teacher1@test.com', N'Mathematics'),
(N'Test Teacher 2', N'teacher2@test.com', N'Languages');
INSERT INTO assignment (TeacherID, SubjectID, AssignedDate) VALUES
(1, 4, '2025-09-01'), (2, 1, '2025-09-01'), (2, 2, '2025-09-15'), (3, 3, '2025-10-01');
END
