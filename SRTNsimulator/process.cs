namespace SRTNsimulator
{
    public class Process
    {
        public string ProcessID { get; set; }

        public int BurstTime { get; set; }
        public int ArrivalTime { get; set; }
        public int RemainingTime { get; set; }

        public int CompletionTime { get; set; }
        public int TurnaroundTime { get; set; }
        public int WaitingTime { get; set; }
    }
}

public class Process
{
    public string ProcessID { get; set; }
    public double ArrivalTime { get; set; }
    public double BurstTime { get; set; }
    public double RemainingTime { get; set; }

    public double CompletionTime { get; set; }
    public double TurnaroundTime { get; set; }
    public double WaitingTime { get; set; }
}