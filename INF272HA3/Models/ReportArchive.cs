// Models/ReportArchive.cs
using System;
//u24673898
//Franky Liu 
public class ReportArchive
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public string FileType { get; set; }  // "PDF",  
    public string FilePath { get; set; }
    public DateTime CreatedDate { get; set; }
    public long FileSize { get; set; }
    public string Description { get; set; }  // Rich text description from Summernote
}