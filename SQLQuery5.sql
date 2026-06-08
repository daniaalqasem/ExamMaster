USE ExamDB;

SELECT q.Id AS QuestionId,
       q.Text AS QuestionText,
       ao.Text AS CorrectOption
FROM Questions q
JOIN AnswerOptions ao
     ON q.CorrectOptionId = ao.Id;
