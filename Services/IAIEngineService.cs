using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public interface IAIEngineService
    {
        Task<SkillAnalysis> AnalyzeSkillsAsync(Guid studentId, List<string> currentSkills);
        Task<SkillAnalysis> AnalyzeResumeSkillsAsync(Guid studentId, string resumeText, string targetRole);
        Task<string> RewriteResumeAsync(string parsedText);
        Task<ATSScan> ScanResumeAgainstJdAsync(Guid resumeId, Guid jobPostingId, string resumeText, string jdText);
        Task<ResumeScreenResult> ScreenResumeDirectAsync(string resumeText, string targetRole, string? jobDescription = null);
        Task<int> EvaluateInterviewTranscriptAsync(string transcriptsJson, string roleType);
        Task<string> GetInterviewFeedbackAsync(string transcriptsJson, int score);
        Task<List<string>> GenerateResumeAwareQuestionsAsync(Student student, string roleType);
        Task<string> EvaluateAnswerAndGetFollowUpAsync(string transcriptsJson, string currentQuestion, string candidateAnswer, string roleType);
    }
}
