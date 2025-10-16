using OpenAI.Chat;

namespace ClinicProfile.Api.Services;

/// <summary>
/// Service for generating custom pages using OpenAI
/// </summary>
public class OpenAIPageGeneratorService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<OpenAIPageGeneratorService> _logger;

    public OpenAIPageGeneratorService(
        ChatClient chatClient,
        ILogger<OpenAIPageGeneratorService> logger)
    {
        _chatClient = chatClient;
        _logger = logger;
    }

    /// <summary>
    /// Generate a custom page based on user description
    /// </summary>
    /// <param name="description">User's description of the desired page</param>
    /// <param name="pageType">Type of page to generate (html, markdown, react)</param>
    /// <returns>Generated page content</returns>
    public async Task<PageGenerationResult> GeneratePageAsync(string description, string pageType = "html")
    {
        try
        {
            var systemPrompt = GetSystemPrompt(pageType);
            var userPrompt = $"Generate a page based on the following description:\n\n{description}";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            };

            _logger.LogInformation("Generating {PageType} page with OpenAI for description: {Description}", 
                pageType, description);

            var completion = await _chatClient.CompleteChatAsync(messages);
            var generatedContent = completion.Value.Content[0].Text;

            _logger.LogInformation("Successfully generated {PageType} page with {Length} characters", 
                pageType, generatedContent.Length);

            return new PageGenerationResult
            {
                Success = true,
                Content = generatedContent,
                PageType = pageType,
                TokensUsed = completion.Value.Usage.TotalTokens,
                Message = "Page generated successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate page with OpenAI");
            return new PageGenerationResult
            {
                Success = false,
                Content = string.Empty,
                PageType = pageType,
                TokensUsed = 0,
                Message = $"Failed to generate page: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Generate page suggestions based on patient data
    /// </summary>
    public async Task<List<string>> GeneratePageSuggestionsAsync(string patientContext)
    {
        try
        {
            var systemPrompt = @"You are a helpful assistant that suggests creative and useful page ideas for a healthcare patient portal. 
Provide 5 concise page suggestions based on the patient's context.
Return only the suggestions as a numbered list, one per line.";

            var userPrompt = $"Patient context:\n{patientContext}\n\nSuggest 5 useful page ideas for this patient.";

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            };

            var completion = await _chatClient.CompleteChatAsync(messages);
            var response = completion.Value.Content[0].Text;

            // Parse the numbered list into individual suggestions
            var suggestions = response
                .Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.TrimStart('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', ' ', '-'))
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();

            return suggestions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate page suggestions");
            return new List<string> { "Unable to generate suggestions at this time" };
        }
    }

    /// <summary>
    /// Get the appropriate system prompt based on page type
    /// </summary>
    private string GetSystemPrompt(string pageType)
    {
        return pageType.ToLower() switch
        {
            "html" => @"You are an expert web developer. Generate complete, modern, responsive HTML pages with inline CSS.
Include proper HTML5 structure, semantic tags, and beautiful styling.
The page should be production-ready and visually appealing.
Use modern design principles with good typography, spacing, and colors.
Do not include explanations, only return the HTML code.",

            "markdown" => @"You are an expert technical writer. Generate well-structured Markdown content.
Use proper headings, lists, code blocks, and formatting.
Make the content clear, organized, and easy to read.
Do not include explanations, only return the Markdown content.",

            "react" => @"You are an expert React developer. Generate a complete React functional component using modern hooks.
Use TypeScript if beneficial, include proper prop types, and follow React best practices.
The component should be production-ready with good UI/UX.
Include inline styles using styled-components pattern or Tailwind classes in comments.
Do not include explanations, only return the React component code.",

            "dashboard" => @"You are an expert in data visualization and dashboard design.
Generate an interactive HTML dashboard with charts, cards, and metrics.
Use modern CSS Grid/Flexbox layouts and include sample data.
Make it responsive and visually appealing with proper use of colors and spacing.
Do not include explanations, only return the HTML code.",

            _ => @"You are an expert web developer. Generate complete, modern, responsive HTML pages with inline CSS.
Follow best practices and make the page production-ready and visually appealing.
Do not include explanations, only return the code."
        };
    }
}

/// <summary>
/// Result of page generation
/// </summary>
public class PageGenerationResult
{
    public bool Success { get; set; }
    public string Content { get; set; } = string.Empty;
    public string PageType { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public string Message { get; set; } = string.Empty;
}

