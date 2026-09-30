using MediatR;

namespace CouncilSpending.Application.Commands.ProcessScrapedFile;

public class ProcessScrapedFileCommand : IRequest<ProcessScrapedFileResult>
{
    public int ScrapedFileId { get; set; }

    public ProcessScrapedFileCommand(int scrapedFileId)
    {
        ScrapedFileId = scrapedFileId;
    }
}

public class ProcessScrapedFileResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int NewRows { get; set; }
    public int DuplicateRows { get; set; }
    public int SkippedRows { get; set; }
}
