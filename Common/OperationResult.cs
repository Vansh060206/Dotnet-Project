using System;
public class OperationResult
{
    public bool success {get; set;}
    public string message {get; set;}="";
    public ErrorType ErrorType { get; set; }
}

