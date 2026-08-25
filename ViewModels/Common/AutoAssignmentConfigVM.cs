namespace ViewModels.Common
{
    public class AutoAssignmentConfigVM
    {
        public int Id { get; set; }
        public bool IsEnabled { get; set; }
        public int MaxChatsPerAgent { get; set; }
        public string AssignmentMode { get; set; } = "least-busy";
    }
}
